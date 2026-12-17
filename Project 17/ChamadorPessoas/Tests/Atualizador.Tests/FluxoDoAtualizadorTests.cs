using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using ChamadorPessoas.Atualizador.Arquivos;

namespace ChamadorPessoas.Atualizador.Tests;

public class FluxoDoAtualizadorTests
{
    private static readonly string HOSTNAME = Path.Combine(Environment.SystemDirectory, "hostname.exe");

    private static int IdDeProcessoJaEncerrado()
    {
        using var processo = Process.Start(new ProcessStartInfo(HOSTNAME) { UseShellExecute = false, CreateNoWindow = true });
        processo.WaitForExit();
        return processo.Id;
    }

    private static string[] Pedido(string zip, string pasta, int pid)
    {
        return new[] { "--pacote", zip, "--pasta", pasta, "--pid", pid.ToString(), "--abrir", HOSTNAME };
    }

    [Fact]
    public void Executar_com_pedido_valido_troca_os_arquivos_registra_e_devolve_sucesso()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/Guiche.exe", "v1");
        var zip = raiz.CriarZip("p.zip", new Dictionary<string, string> { ["Guiche.exe"] = "v2" });

        var codigo = new FluxoDoAtualizador(TimeSpan.FromSeconds(5)).Executar(Pedido(zip, raiz.Em("app"), IdDeProcessoJaEncerrado()));

        Assert.Equal(FluxoDoAtualizador.SUCESSO, codigo);
        Assert.Equal("v2", raiz.Ler("app/Guiche.exe"));
        Assert.Contains("Atualização aplicada", raiz.Ler("app/" + ItensPreservados.ARQUIVO_DE_LOG));
    }

    [Fact]
    public void Executar_com_zip_invalido_devolve_falha_registra_o_motivo_e_mantem_a_versao_anterior()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/Guiche.exe", "v1");
        var zip = raiz.Escrever("p.zip", "isto nao e um zip");

        var codigo = new FluxoDoAtualizador(TimeSpan.FromSeconds(5)).Executar(Pedido(zip, raiz.Em("app"), IdDeProcessoJaEncerrado()));

        Assert.Equal(FluxoDoAtualizador.FALHA_NA_TROCA, codigo);
        Assert.Equal("v1", raiz.Ler("app/Guiche.exe"));
        Assert.Contains("Falha na troca", raiz.Ler("app/" + ItensPreservados.ARQUIVO_DE_LOG));
    }

    [Fact]
    public void Executar_com_pedido_incompleto_devolve_pedido_invalido()
    {
        Assert.Equal(FluxoDoAtualizador.PEDIDO_INVALIDO, new FluxoDoAtualizador().Executar(new[] { "--pacote", "p.zip" }));
    }

    [Fact]
    public void Executar_com_aplicativo_que_nao_fecha_nao_troca_nada()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/Guiche.exe", "v1");
        var zip = raiz.CriarZip("p.zip", new Dictionary<string, string> { ["Guiche.exe"] = "v2" });

        var codigo = new FluxoDoAtualizador(TimeSpan.FromMilliseconds(200)).Executar(Pedido(zip, raiz.Em("app"), Process.GetCurrentProcess().Id));

        Assert.Equal(FluxoDoAtualizador.APLICATIVO_NAO_FECHOU, codigo);
        Assert.Equal("v1", raiz.Ler("app/Guiche.exe"));
    }
}
