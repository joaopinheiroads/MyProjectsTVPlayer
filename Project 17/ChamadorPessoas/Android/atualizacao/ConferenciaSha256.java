package br.com.tvplayer.chamadorpessoas.guiche.atualizacao;

import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

public final class ConferenciaSha256 implements ConferenciaDePacote
{
    private static final String ALGORITMO = "SHA-256";
    private static final char[] DIGITOS = "0123456789abcdef".toCharArray();

    @Override
    public boolean confere(File arquivo, String sha256Esperado)
    {
        if (arquivo == null || sha256Esperado == null)
        {
            return false;
        }

        try
        {
            return hexadecimalDe(arquivo).equalsIgnoreCase(sha256Esperado.trim());
        }
        catch (IOException erro)
        {
            return false;
        }
        catch (NoSuchAlgorithmException erro)
        {
            return false;
        }
    }

    private static String hexadecimalDe(File arquivo) throws IOException, NoSuchAlgorithmException
    {
        MessageDigest resumo = MessageDigest.getInstance(ALGORITMO);
        InputStream entrada = new FileInputStream(arquivo);

        try
        {
            byte[] bloco = new byte[8192];
            int lidos;
            while ((lidos = entrada.read(bloco)) != -1)
            {
                resumo.update(bloco, 0, lidos);
            }
        }
        finally
        {
            entrada.close();
        }

        return emHexadecimal(resumo.digest());
    }

    private static String emHexadecimal(byte[] bytes)
    {
        char[] texto = new char[bytes.length * 2];
        for (int i = 0; i < bytes.length; i++)
        {
            texto[i * 2] = DIGITOS[(bytes[i] >> 4) & 0x0F];
            texto[i * 2 + 1] = DIGITOS[bytes[i] & 0x0F];
        }
        return new String(texto);
    }
}
