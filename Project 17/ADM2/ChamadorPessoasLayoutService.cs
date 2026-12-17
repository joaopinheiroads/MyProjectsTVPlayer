using PlayerVideo.Classes;
using PlayerVideo.Classes.ChamadorPessoas;
using PlayerVideo.DataRepositories;
using PlayerVideo.EntityDataModel;
using PlayerVideo.Interfaces.DataServices;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PlayerVideo.DataServices
{
    public class ChamadorPessoasLayoutService : IChamadorPessoasLayoutService
    {
        private const string MENSAGEM_FALHA_AO_GRAVAR = "Não foi possível gravar. Tente novamente.";
        private const string MENSAGEM_LAYOUT_NAO_ENCONTRADO = "Layout não encontrado.";
        private const string MENSAGEM_LAYOUT_EM_USO = "Impossível excluir. O layout está sendo usado.";
        private const string MENSAGEM_TERMINAL_NAO_HABILITADO = "Há player que não está habilitado como Chamador de Pessoas.";

        private readonly UnitOfWork uow;

        public ChamadorPessoasLayoutService() => uow = new UnitOfWork();

        public IEnumerable<ChamadorPessoasLayoutDto> Listar(int usuarioId)
        {
            return uow.ChamadorPessoasLayoutRepository.ListarAtivosDoEscopo(EscopoDoUsuario(usuarioId)).Select(ParaDto).ToList();
        }

        public ChamadorPessoasLayoutDto Obter(int id, int usuarioId)
        {
            var layout = ObterVisivelAoUsuario(id, usuarioId, false);
            return layout == null || !layout.Ativo ? null : ParaDto(layout);
        }

        public ResultadoOperacao Salvar(ChamadorPessoasLayoutDto dto, int usuarioId)
        {
            var erro = ChamadorPessoasValidador.PrimeiroErro(dto);
            if (erro != null)
                return ResultadoOperacao.Falha(erro);

            var agora = DateTime.Now;
            ChamadorPessoasLayout layout;

            if (dto.Id > 0)
            {
                layout = ObterVisivelAoUsuario(dto.Id, usuarioId, true);
                if (layout == null || !layout.Ativo)
                    return ResultadoOperacao.Falha(MENSAGEM_LAYOUT_NAO_ENCONTRADO);
                layout.DataAlteracao = agora;
            }
            else
            {
                layout = new ChamadorPessoasLayout { Ativo = true, UsuarioIDCadastrou = usuarioId, DataCadastro = agora };
                uow.ChamadorPessoasLayoutRepository.Add(layout);
            }

            Preencher(layout, dto);

            return uow.SaveChanges() ? ResultadoOperacao.Ok(layout.ID) : ResultadoOperacao.Falha(MENSAGEM_FALHA_AO_GRAVAR);
        }

        public ResultadoOperacao Excluir(int id, int usuarioId)
        {
            var layout = ObterVisivelAoUsuario(id, usuarioId, true);
            if (layout == null || !layout.Ativo)
                return ResultadoOperacao.Falha(MENSAGEM_LAYOUT_NAO_ENCONTRADO);

            if (uow.ChamadorPessoasLayoutTerminalRepository.ExisteVinculoAtivoDoLayout(id))
                return ResultadoOperacao.Falha(MENSAGEM_LAYOUT_EM_USO);

            Desativar(layout, usuarioId);

            return uow.SaveChanges() ? ResultadoOperacao.Ok(id) : ResultadoOperacao.Falha(MENSAGEM_FALHA_AO_GRAVAR);
        }

        public IEnumerable<TerminalResumo> ListarTerminais(int usuarioId)
        {
            return uow.TerminalRepository.ListarResumoPorUsuarioETipo(usuarioId, (int)TipoTerminal.ChamadorPessoas);
        }

        public IEnumerable<int> ListarTerminaisIdsDoLayout(int layoutId, int usuarioId)
        {
            if (ObterVisivelAoUsuario(layoutId, usuarioId, false) == null)
                return Enumerable.Empty<int>();

            return uow.ChamadorPessoasLayoutTerminalRepository.ListarTerminaisIdsAtivosDoLayout(layoutId);
        }

        public IEnumerable<ChamadorPessoasLayoutTerminaisDto> ListarBuscaDeLayouts(int usuarioId)
        {
            var usuario = uow.UsuarioRepository.GetUsuarioByID(usuarioId, false);
            if (usuario == null || !EhMasterAdmin(usuario))
                return null;

            return uow.ChamadorPessoasLayoutTerminalRepository.ListarAtivosComTerminal()
                .GroupBy(vinculo => vinculo.LayoutID)
                .Select(grupo => new ChamadorPessoasLayoutTerminaisDto
                {
                    LayoutId = grupo.Key,
                    Terminais = grupo.Select(NomeDoTerminal).Distinct().ToList()
                })
                .ToList();
        }

        public ResultadoOperacao Vincular(int layoutId, IEnumerable<int> terminaisIds, int usuarioId)
        {
            var layout = ObterVisivelAoUsuario(layoutId, usuarioId, false);
            if (layout == null || !layout.Ativo)
                return ResultadoOperacao.Falha(MENSAGEM_LAYOUT_NAO_ENCONTRADO);

            var selecionados = (terminaisIds ?? Enumerable.Empty<int>()).Distinct().ToList();

            var habilitados = ListarTerminais(usuarioId).GroupBy(terminal => terminal.ID).ToDictionary(grupo => grupo.Key, grupo => grupo.First().Alias);
            if (selecionados.Any(terminalId => !habilitados.ContainsKey(terminalId)))
                return ResultadoOperacao.Falha(MENSAGEM_TERMINAL_NAO_HABILITADO);

            var vinculos = uow.ChamadorPessoasLayoutTerminalRepository;
            var ativosDoLayout = vinculos.ListarAtivosDoLayout(layoutId).ToList();

            foreach (var vinculo in ativosDoLayout.Where(v => !selecionados.Contains(v.TerminalID)))
                Desativar(vinculo, usuarioId);

            var jaVinculados = ativosDoLayout.Select(v => v.TerminalID).ToList();
            var novos = selecionados.Where(terminalId => !jaVinculados.Contains(terminalId)).ToList();

            foreach (var vinculo in vinculos.ListarAtivosDosTerminais(novos))
                Desativar(vinculo, usuarioId);

            foreach (var terminalId in novos)
                vinculos.Add(NovoVinculo(layoutId, terminalId, habilitados[terminalId], usuarioId));

            return uow.SaveChanges() ? ResultadoOperacao.Ok(layoutId) : ResultadoOperacao.Falha(MENSAGEM_FALHA_AO_GRAVAR);
        }

        public void Dispose()
        {
            uow.Dispose();
        }

        private ChamadorPessoasLayout ObterVisivelAoUsuario(int id, int usuarioId, bool tracking)
        {
            return uow.ChamadorPessoasLayoutRepository.ObterDoEscopo(id, EscopoDoUsuario(usuarioId), tracking);
        }

        private int? EscopoDoUsuario(int usuarioId)
        {
            var usuario = uow.UsuarioRepository.GetUsuarioByID(usuarioId, false);
            if (usuario == null)
                return 0;

            return EhMasterAdmin(usuario) ? (int?)null : usuario.EmpresaId ?? 0;
        }

        private static string NomeDoTerminal(ChamadorPessoasLayoutTerminal vinculo)
        {
            var terminal = vinculo.Terminal;
            if (terminal == null)
                return vinculo.TerminalAlias;

            return string.IsNullOrWhiteSpace(terminal.AliasCliente) ? terminal.Alias : terminal.Alias + " " + terminal.AliasCliente;
        }

        private static bool EhMasterAdmin(Usuario usuario)
        {
            return !usuario.EmpresaId.HasValue && !usuario.GrupoId.HasValue && !usuario.ClienteWhiteLabelId.HasValue;
        }

        private static void Preencher(ChamadorPessoasLayout layout, ChamadorPessoasLayoutDto dto)
        {
            layout.Nome = dto.Nome.Trim();
            layout.CorFundoTela = dto.CorFundoTela.ToUpperInvariant();
            layout.CorFundoFaixa = dto.CorFundoFaixa.ToUpperInvariant();
            layout.CorNome = dto.CorNome.ToUpperInvariant();
            layout.CorGuiche = dto.CorGuiche.ToUpperInvariant();
            layout.CorPisca = dto.CorPisca.ToUpperInvariant();
            layout.Fonte = FontesDoPainel.Normalizar(dto.Fonte);
            layout.SobreporMidia = dto.SobreporMidia;
            layout.Param = ChamadorPessoasParam.Montar(layout);
        }

        private static ChamadorPessoasLayoutDto ParaDto(ChamadorPessoasLayout layout)
        {
            return new ChamadorPessoasLayoutDto
            {
                Id = layout.ID,
                Nome = layout.Nome,
                CorFundoTela = layout.CorFundoTela,
                CorFundoFaixa = layout.CorFundoFaixa,
                CorNome = layout.CorNome,
                CorGuiche = layout.CorGuiche,
                CorPisca = layout.CorPisca,
                Fonte = layout.Fonte,
                SobreporMidia = layout.SobreporMidia
            };
        }

        private static ChamadorPessoasLayoutTerminal NovoVinculo(int layoutId, int terminalId, string terminalAlias, int usuarioId)
        {
            return new ChamadorPessoasLayoutTerminal
            {
                LayoutID = layoutId,
                TerminalID = terminalId,
                TerminalAlias = terminalAlias,
                Ativo = true,
                UsuarioIDCadastrou = usuarioId,
                DataCriacao = DateTime.Now
            };
        }

        private static void Desativar(ChamadorPessoasLayout layout, int usuarioId)
        {
            layout.Ativo = false;
            layout.DataAlteracao = DateTime.Now;
            layout.UsuarioIDDesativou = usuarioId;
        }

        private static void Desativar(ChamadorPessoasLayoutTerminal vinculo, int usuarioId)
        {
            vinculo.Ativo = false;
            vinculo.DataAlteracao = DateTime.Now;
            vinculo.UsuarioIDDesativou = usuarioId;
        }
    }
}
