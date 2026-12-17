package br.com.tvplayer.chamadorpessoas.guiche.rede;

import br.com.tvplayer.chamadorpessoas.guiche.modelo.ConfiguracaoGuiche;
import br.com.tvplayer.chamadorpessoas.guiche.protocolo.CodificacaoPwd;

import java.io.IOException;
import java.net.DatagramPacket;
import java.net.DatagramSocket;
import java.net.InetAddress;

public final class EnviadorUdp implements EnviadorMensagem, EnviadorDireto
{
    private final ConfiguracaoGuiche configuracao;

    public EnviadorUdp(ConfiguracaoGuiche configuracao)
    {
        this.configuracao = configuracao;
    }

    @Override
    public void enviar(String mensagem) throws IOException
    {
        transmitir(EnderecoDestino.resolver(configuracao), mensagem);
    }

    @Override
    public void enviarPara(String endereco, String mensagem) throws IOException
    {
        transmitir(EnderecoDestino.paraEndereco(endereco), mensagem);
    }

    private void transmitir(InetAddress endereco, String mensagem) throws IOException
    {
        int porta = Porta.converter(configuracao.getPortaSaida());
        byte[] dados = CodificacaoPwd.paraBytes(mensagem);

        try (DatagramSocket socket = new DatagramSocket())
        {
            socket.setBroadcast(true);
            socket.send(new DatagramPacket(dados, dados.length, endereco, porta));
        }
    }
}
