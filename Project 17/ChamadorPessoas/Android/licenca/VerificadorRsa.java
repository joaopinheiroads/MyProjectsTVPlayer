package br.com.tvplayer.chamadorpessoas.guiche.licenca;

import org.w3c.dom.Element;
import org.w3c.dom.NodeList;
import org.xml.sax.InputSource;

import java.io.StringReader;
import java.math.BigInteger;
import java.nio.charset.Charset;
import java.security.KeyFactory;
import java.security.PublicKey;
import java.security.Signature;
import java.security.spec.RSAPublicKeySpec;

import javax.xml.parsers.DocumentBuilderFactory;

public final class VerificadorRsa implements VerificadorDeAssinatura
{
    private static final String ALGORITMO_DA_ASSINATURA = "SHA256withRSA";
    private static final String ALGORITMO_DA_CHAVE = "RSA";
    private static final String MODULO = "Modulus";
    private static final String EXPOENTE = "Exponent";
    private static final Charset UTF8 = Charset.forName("UTF-8");

    private final PublicKey chavePublica;

    public VerificadorRsa(String chavePublicaXml)
    {
        if (chavePublicaXml == null)
        {
            throw new IllegalArgumentException("chave publica ausente");
        }

        this.chavePublica = montarChave(chavePublicaXml);
    }

    @Override
    public boolean confere(String texto, String assinatura)
    {
        if (texto == null || texto.isEmpty() || assinatura == null || assinatura.trim().isEmpty())
        {
            return false;
        }

        try
        {
            byte[] bytesDaAssinatura = Base64Puro.decodificar(assinatura);
            Signature verificador = Signature.getInstance(ALGORITMO_DA_ASSINATURA);
            verificador.initVerify(chavePublica);
            verificador.update(texto.getBytes(UTF8));
            return verificador.verify(bytesDaAssinatura);
        }
        catch (Exception erro)
        {
            return false;
        }
    }

    private static PublicKey montarChave(String chavePublicaXml)
    {
        try
        {
            Element raiz = DocumentBuilderFactory.newInstance()
                .newDocumentBuilder()
                .parse(new InputSource(new StringReader(chavePublicaXml)))
                .getDocumentElement();

            BigInteger modulo = new BigInteger(1, Base64Puro.decodificar(valorDe(raiz, MODULO)));
            BigInteger expoente = new BigInteger(1, Base64Puro.decodificar(valorDe(raiz, EXPOENTE)));

            return KeyFactory.getInstance(ALGORITMO_DA_CHAVE).generatePublic(new RSAPublicKeySpec(modulo, expoente));
        }
        catch (Exception erro)
        {
            throw new IllegalArgumentException("chave publica invalida", erro);
        }
    }

    private static String valorDe(Element raiz, String nome)
    {
        NodeList encontrados = raiz.getElementsByTagName(nome);

        if (encontrados.getLength() == 0)
        {
            throw new IllegalArgumentException("falta " + nome);
        }

        return encontrados.item(0).getTextContent();
    }
}
