using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;

namespace Dojinho.Services
{
    public class ParametrosValidarCondutor
    {
        public Condutor Condutor { get; set; }
        public string Senha { get; set; }
        public string BancoCliente { get; set; }
        public string DescricaoEntrada { get; set; }
        public int CodigoCliente { get; set; }
        public Veiculo Veiculo { get; set; }
        public Requisicao Requisicao { get; set; }

        public ParametrosValidarCondutor (Condutor condutor, string senha, string bancoCliente, string descricaoEntrada, int codigoCliente, Veiculo veiculo, Requisicao requisicao)
        {
            this.Condutor = condutor;
            this.Senha = senha;
            this.BancoCliente = bancoCliente;
            this.DescricaoEntrada = descricaoEntrada;
            this.CodigoCliente = codigoCliente;
            this.Veiculo = veiculo;
            this.Requisicao = requisicao;
        }
    }
}
