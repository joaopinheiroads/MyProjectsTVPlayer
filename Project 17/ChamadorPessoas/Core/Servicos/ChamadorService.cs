using System;
using System.Collections.Generic;
using System.Linq;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;
using ChamadorPessoas.Core.Protocolo;
using ChamadorPessoas.Core.Validacao;

namespace ChamadorPessoas.Core.Servicos
{
    public class ChamadorService
    {
        private readonly IRepositorioFila _repositorio;
        private readonly IEnviadorMensagem _enviador;
        private string _guiche;
        private readonly Func<DateTime> _agora;
        private readonly FilaGuiche _fila;

        public ChamadorService(IRepositorioFila repositorio, IEnviadorMensagem enviador, string guiche)
            : this(repositorio, enviador, guiche, () => DateTime.Now)
        {
        }

        public ChamadorService(IRepositorioFila repositorio, IEnviadorMensagem enviador, string guiche, Func<DateTime> agora)
        {
            if (repositorio == null)
            {
                throw new ArgumentNullException(nameof(repositorio));
            }

            if (enviador == null)
            {
                throw new ArgumentNullException(nameof(enviador));
            }

            if (guiche == null)
            {
                throw new ArgumentNullException(nameof(guiche));
            }

            if (agora == null)
            {
                throw new ArgumentNullException(nameof(agora));
            }

            _repositorio = repositorio;
            _enviador = enviador;
            _guiche = guiche;
            _agora = agora;
            _fila = CarregarFila();
        }

        public string Guiche => _guiche;

        public void RenomearGuiche(string novoNome)
        {
            if (!ValidadorNomeGuiche.EhValido(novoNome))
            {
                throw new ArgumentException(ValidadorNomeGuiche.NOME_GUICHE_INVALIDO, nameof(novoNome));
            }

            _guiche = novoNome.Trim();
        }

        public bool VozDoPainelLigada { get; set; } = true;

        public bool SinalDoPainelLigado { get; set; } = true;

        public string RotuloDoPainel { get; set; } = ConfiguracaoRotulo.PADRAO;

        public IReadOnlyList<Pessoa> Aguardando => _fila.Aguardando.AsReadOnly();

        public Pessoa EmAtendimento => _fila.EmAtendimento;

        public Pessoa Cadastrar(string nome, TipoAtendimento tipo)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome da pessoa e obrigatorio.", nameof(nome));
            }

            var pessoa = new Pessoa
            {
                Nome = nome.Trim(),
                Tipo = tipo,
                CadastradaEm = _agora()
            };

            _fila.Aguardando.Add(pessoa);
            _repositorio.Salvar(_fila);
            return pessoa;
        }

        public Pessoa Chamar(TipoAtendimento tipo)
        {
            var pessoa = _fila.Aguardando.Find(p => p.Tipo == tipo);
            if (pessoa == null)
            {
                return null;
            }

            _fila.Aguardando.Remove(pessoa);
            _fila.EmAtendimento = pessoa;
            _repositorio.Salvar(_fila);
            EnviarAjustesDoPainel();
            _enviador.Enviar(MensagemPwd.Chamar(pessoa, _guiche));
            return pessoa;
        }

        public Pessoa Rechamar()
        {
            var pessoa = _fila.EmAtendimento;
            if (pessoa == null)
            {
                return null;
            }

            EnviarAjustesDoPainel();
            _enviador.Enviar(MensagemPwd.Rechamar(pessoa, _guiche));
            return pessoa;
        }

        private void EnviarAjustesDoPainel()
        {
            _enviador.Enviar(MensagemPwd.Rotulo(RotuloDoPainel));
            _enviador.Enviar(MensagemPwd.Audio(VozDoPainelLigada));
            _enviador.Enviar(MensagemPwd.Sinal(SinalDoPainelLigado));
        }

        public void Remover(Pessoa pessoa)
        {
            _fila.Aguardando.Remove(pessoa);
            _repositorio.Salvar(_fila);
        }

        public void MoverNoTipo(Pessoa pessoa, int novaPosicao)
        {
            var mesmoTipo = _fila.Aguardando.Where(p => p.Tipo == pessoa.Tipo).ToList();
            var posicaoAtual = mesmoTipo.IndexOf(pessoa);
            var destino = Math.Max(0, Math.Min(novaPosicao, mesmoTipo.Count - 1));
            if (posicaoAtual < 0 || destino == posicaoAtual)
            {
                return;
            }

            mesmoTipo.RemoveAt(posicaoAtual);
            mesmoTipo.Insert(destino, pessoa);

            var proxima = 0;
            for (var indice = 0; indice < _fila.Aguardando.Count; indice++)
            {
                if (_fila.Aguardando[indice].Tipo == pessoa.Tipo)
                {
                    _fila.Aguardando[indice] = mesmoTipo[proxima++];
                }
            }

            _repositorio.Salvar(_fila);
        }

        public void LimparFila()
        {
            _fila.Aguardando.Clear();
            _fila.EmAtendimento = null;
            _repositorio.Salvar(_fila);
        }

        private FilaGuiche CarregarFila()
        {
            try
            {
                return _repositorio.Carregar();
            }
            catch (Exception erro)
            {
                throw new FilaIlegivelException(erro);
            }
        }
    }
}
