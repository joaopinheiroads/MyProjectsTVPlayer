using System.Collections.Generic;
using System.IO;
using ChamadorPessoas.Atualizador.Arquivos;

namespace ChamadorPessoas.Atualizador.Tests;

public class TrocaDeArquivosTests
{
    [Fact]
    public void Aplicar_substitui_os_arquivos_e_acrescenta_os_novos()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/Guiche.exe", "v1");
        var zip = raiz.CriarZip("p.zip", new Dictionary<string, string> { ["Guiche.exe"] = "v2", ["Nova.dll"] = "n", ["sub/x.dll"] = "x" });

        new TrocaDeArquivos().Aplicar(zip, raiz.Em("app"), "Guiche");

        Assert.Equal("v2", raiz.Ler("app/Guiche.exe"));
        Assert.Equal("n", raiz.Ler("app/Nova.dll"));
        Assert.Equal("x", raiz.Ler("app/sub/x.dll"));
    }

    [Fact]
    public void Aplicar_nao_toca_nos_arquivos_de_dados_nem_na_pasta_historico()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/config.xml", "do-usuario");
        raiz.Escrever("app/historico/historico-2026-11-30.txt", "linha");
        var zip = raiz.CriarZip("p.zip", new Dictionary<string, string>
        {
            ["config.xml"] = "do-pacote",
            ["historico/historico-2026-11-30.txt"] = "do-pacote",
            ["Guiche.exe"] = "v2"
        });

        new TrocaDeArquivos().Aplicar(zip, raiz.Em("app"), "Guiche");

        Assert.Equal("do-usuario", raiz.Ler("app/config.xml"));
        Assert.Equal("linha", raiz.Ler("app/historico/historico-2026-11-30.txt"));
        Assert.Equal("v2", raiz.Ler("app/Guiche.exe"));
    }

    [Fact]
    public void Aplicar_usa_a_subpasta_com_o_nome_do_aplicativo_quando_o_zip_tem_uma()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/Painel.exe", "v1");
        var zip = raiz.CriarZip("p.zip", new Dictionary<string, string>
        {
            ["Guiche/Guiche.exe"] = "g2",
            ["Painel/Painel.exe"] = "p2"
        });

        new TrocaDeArquivos().Aplicar(zip, raiz.Em("app"), "Painel");

        Assert.Equal("p2", raiz.Ler("app/Painel.exe"));
        Assert.False(File.Exists(raiz.Em("app/Guiche.exe")));
        Assert.False(Directory.Exists(raiz.Em("app/Guiche")));
    }

    [Fact]
    public void Aplicar_com_arquivo_travado_lanca_restaura_os_anteriores_e_remove_os_criados()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/a.dll", "a1");
        var travado = raiz.Escrever("app/b.dll", "b1");
        var zip = raiz.CriarZip("p.zip", new Dictionary<string, string> { ["a.dll"] = "a2", ["b.dll"] = "b2", ["c.dll"] = "c2" });

        using (new FileStream(travado, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.ThrowsAny<IOException>(() => new TrocaDeArquivos().Aplicar(zip, raiz.Em("app"), "Guiche"));
        }

        Assert.Equal("a1", raiz.Ler("app/a.dll"));
        Assert.Equal("b1", raiz.Ler("app/b.dll"));
        Assert.False(File.Exists(raiz.Em("app/c.dll")));
    }

    [Fact]
    public void Aplicar_com_zip_invalido_lanca_e_deixa_a_pasta_intacta()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/Guiche.exe", "v1");
        var zip = raiz.Escrever("p.zip", "isto nao e um zip");

        Assert.ThrowsAny<InvalidDataException>(() => new TrocaDeArquivos().Aplicar(zip, raiz.Em("app"), "Guiche"));

        Assert.Equal("v1", raiz.Ler("app/Guiche.exe"));
    }

    [Fact]
    public void Aplicar_aceita_a_pasta_com_barra_no_final()
    {
        using var raiz = new PastaTemporaria();
        raiz.Escrever("app/Guiche.exe", "v1");
        var zip = raiz.CriarZip("p.zip", new Dictionary<string, string> { ["Guiche.exe"] = "v2" });

        new TrocaDeArquivos().Aplicar(zip, raiz.Em("app") + Path.DirectorySeparatorChar, "Guiche");

        Assert.Equal("v2", raiz.Ler("app/Guiche.exe"));
    }
}
