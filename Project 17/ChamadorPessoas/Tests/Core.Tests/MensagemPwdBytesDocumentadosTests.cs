using System;
using ChamadorPessoas.Core.Protocolo;

namespace ChamadorPessoas.Core.Tests;

public class MensagemPwdBytesDocumentadosTests
{
    [Theory]
    [InlineData("pwd_spec;G1;Ana", "70 00 77 00 64 00 5F 00 73 00 70 00 65 00 63 00 3B 00 47 00 31 00 3B 00 41 00 6E 00 61 00")]
    [InlineData("pwd_reload;Ana;G1", "70 00 77 00 64 00 5F 00 72 00 65 00 6C 00 6F 00 61 00 64 00 3B 00 41 00 6E 00 61 00 3B 00 47 00 31 00")]
    [InlineData("pwd_spec;G1;Ana Maria", "70 00 77 00 64 00 5F 00 73 00 70 00 65 00 63 00 3B 00 47 00 31 00 3B 00 41 00 6E 00 61 00 20 00 4D 00 61 00 72 00 69 00 61 00")]
    [InlineData("pwd_audio;0", "70 00 77 00 64 00 5F 00 61 00 75 00 64 00 69 00 6F 00 3B 00 30 00")]
    public void ParaBytes_bate_com_os_exemplos_da_documentacao_do_protocolo(string texto, string hexadecimal)
    {
        var esperado = Array.ConvertAll(hexadecimal.Split(' '), parte => Convert.ToByte(parte, 16));

        Assert.Equal(esperado, MensagemPwd.ParaBytes(texto));
    }
}
