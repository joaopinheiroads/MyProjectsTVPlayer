using System;
using System.Diagnostics;
using System.IO;
using ChamadorPessoas.Atualizador.Arquivos;
using ChamadorPessoas.Atualizador.Pedido;
using ChamadorPessoas.Atualizador.Processos;
using ChamadorPessoas.Atualizador.Registro;

namespace ChamadorPessoas.Atualizador
{
    public class FluxoDoAtualizador
    {
        public const int SUCESSO = 0;
        public const int FALHA_NA_TROCA = 1;
        public const int PEDIDO_INVALIDO = 2;
        public const int APLICATIVO_NAO_FECHOU = 3;

        private static readonly TimeSpan ESPERA_PELO_APLICATIVO = TimeSpan.FromSeconds(30);

        private readonly TimeSpan _espera;

        public FluxoDoAtualizador()
            : this(ESPERA_PELO_APLICATIVO)
        {
        }

        public FluxoDoAtualizador(TimeSpan espera)
        {
            _espera = espera;
        }

        public int Executar(string[] argumentos)
        {
            var pedido = LeitorDePedido.Ler(argumentos);
            if (pedido == null)
            {
                return PEDIDO_INVALIDO;
            }

            var registro = new RegistroEmArquivo(Path.Combine(pedido.Pasta, ItensPreservados.ARQUIVO_DE_LOG));
            if (!EsperaDoProcesso.Aguardar(pedido.IdDoProcesso, _espera))
            {
                registro.Registrar("O aplicativo não fechou a tempo; nada foi trocado.");
                return APLICATIVO_NAO_FECHOU;
            }

            var codigo = Trocar(pedido, registro);
            Reabrir(pedido, registro);
            return codigo;
        }

        private static int Trocar(PedidoDeAtualizacao pedido, RegistroEmArquivo registro)
        {
            try
            {
                new TrocaDeArquivos().Aplicar(pedido.Pacote, pedido.Pasta, pedido.NomeDoAplicativo);
                registro.Registrar("Atualização aplicada: " + pedido.Pacote);
                return SUCESSO;
            }
            catch (Exception excecao)
            {
                registro.Registrar("Falha na troca, versão anterior restaurada: " + excecao.Message);
                return FALHA_NA_TROCA;
            }
        }

        private static void Reabrir(PedidoDeAtualizacao pedido, RegistroEmArquivo registro)
        {
            try
            {
                var inicio = new ProcessStartInfo(pedido.ExecutavelParaReabrir)
                {
                    WorkingDirectory = pedido.Pasta,
                    UseShellExecute = false
                };

                using (Process.Start(inicio))
                {
                }
            }
            catch (Exception excecao)
            {
                registro.Registrar("Não foi possível reabrir o aplicativo: " + excecao.Message);
            }
        }
    }
}
