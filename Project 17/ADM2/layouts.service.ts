import { Injectable, inject } from '@angular/core';
import { LayoutChamador, ResultadoOperacao, TerminalResumo } from './layout-chamador';
import { ServidorChamador } from './servidor-chamador';

interface LayoutServidor {
  Id: number;
  Nome: string;
  CorFundoTela: string;
  CorFundoFaixa: string;
  CorNome: string;
  CorGuiche: string;
  CorPisca: string;
  Fonte: string;
  SobreporMidia: boolean;
}

interface BuscaServidor {
  LayoutId: number;
  Terminais: string[];
}

interface TerminalServidor {
  ID: number;
  Alias: string;
  AliasCliente: string;
}

export interface ResultadoServidor {
  Sucesso: boolean;
  Mensagem: string;
  Id: number;
}

const doServidor = (layout: LayoutServidor): LayoutChamador => ({
  id: layout.Id,
  nome: layout.Nome,
  corFundoTela: layout.CorFundoTela,
  corFundoFaixa: layout.CorFundoFaixa,
  corNome: layout.CorNome,
  corGuiche: layout.CorGuiche,
  corPisca: layout.CorPisca,
  fonte: layout.Fonte,
  sobreporMidia: layout.SobreporMidia,
});

const paraServidor = (layout: LayoutChamador): LayoutServidor => ({
  Id: layout.id,
  Nome: layout.nome,
  CorFundoTela: layout.corFundoTela,
  CorFundoFaixa: layout.corFundoFaixa,
  CorNome: layout.corNome,
  CorGuiche: layout.corGuiche,
  CorPisca: layout.corPisca,
  Fonte: layout.fonte,
  SobreporMidia: layout.sobreporMidia,
});

export const resultadoDoServidor = (resultado: ResultadoServidor): ResultadoOperacao => ({
  sucesso: resultado.Sucesso,
  mensagem: resultado.Mensagem,
  id: resultado.Id,
});

@Injectable({ providedIn: 'root' })
export class LayoutsService {
  private readonly servidor = inject(ServidorChamador);

  fontes(): Promise<string[]> {
    return this.servidor.chamar<string[]>('ListarFontes');
  }

  async listar(): Promise<LayoutChamador[]> {
    const layouts = await this.servidor.chamar<LayoutServidor[]>('ListarLayouts');
    return layouts.map(doServidor);
  }

  async terminaisPorLayout(): Promise<Map<number, string[]> | null> {
    const busca = await this.servidor.chamar<BuscaServidor[] | null>('ListarBuscaDeLayouts');
    return busca ? new Map(busca.map((item) => [item.LayoutId, item.Terminais])) : null;
  }

  async obter(id: number): Promise<LayoutChamador | null> {
    const layout = await this.servidor.chamar<LayoutServidor | null>('ObterLayout', { id });
    return layout ? doServidor(layout) : null;
  }

  async salvar(layout: LayoutChamador): Promise<ResultadoOperacao> {
    const resultado = await this.servidor.chamar<ResultadoServidor>('SalvarLayout', {
      layout: paraServidor(layout),
    });
    return resultadoDoServidor(resultado);
  }

  async excluir(id: number): Promise<ResultadoOperacao> {
    const resultado = await this.servidor.chamar<ResultadoServidor>('ExcluirLayout', { id });
    return resultadoDoServidor(resultado);
  }

  async terminais(): Promise<TerminalResumo[]> {
    const terminais = await this.servidor.chamar<TerminalServidor[]>('ListarTerminais');
    return terminais.map((terminal) => ({
      id: terminal.ID,
      alias: terminal.Alias,
      aliasCliente: terminal.AliasCliente,
    }));
  }

  terminaisDoLayout(layoutId: number): Promise<number[]> {
    return this.servidor.chamar<number[]>('ListarTerminaisDoLayout', { layoutId });
  }

  async vincular(layoutId: number, terminaisIds: number[]): Promise<ResultadoOperacao> {
    const resultado = await this.servidor.chamar<ResultadoServidor>('VincularTerminais', {
      layoutId,
      terminaisIds,
    });
    return resultadoDoServidor(resultado);
  }
}
