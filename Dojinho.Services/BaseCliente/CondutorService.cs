using Dojinho.Data.Interfaces.BaseCliente;
using Dojinho.Domain;
using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;
using Dojinho.Domain.Icode;
using Dojinho.Services.Interfaces.BaseCliente;
using Dojinho.Services.Interfaces.Icode;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Dojinho.Services.BaseCliente
{
    public class CondutorService
    {
        private readonly ICondutorRepository _condutorRepository;
        private readonly IPermissaoXClienteService _permissaoXClienteService;
        private readonly IVeiculoService _veiculoService;

        public CondutorService(ICondutorRepository condutorRepository,
                               IPermissaoXClienteService permissaoXClienteService,
                               IVeiculoService veiculoService)
        {
            _condutorRepository = condutorRepository;
            _permissaoXClienteService = permissaoXClienteService;
            _veiculoService = veiculoService;
        }

        public ERetorno ValidarCondutor(ParametrosValidarCondutor parametros)
        {
            var permissao = _permissaoXClienteService.ObterPermissao(parametros.CodigoCliente, Permissao.MenuRestricao);

            if (parametros.Condutor == null)
                return ERetorno.CondutorNaoLocalizado;

            if (!parametros.Condutor.Status) return ERetorno.CondutorBloqueado;

            if (EManual(parametros.Senha, parametros.DescricaoEntrada)) return VerificaCNHCondutor(parametros.Condutor, permissao, parametros.BancoCliente, parametros.Requisicao);

            if (string.IsNullOrEmpty(parametros.Condutor.Senha)) return ValidacaoSenhaVazia(parametros.Condutor, parametros.Senha, parametros.BancoCliente);

            if (!ValidaSenha(parametros.Condutor, parametros.Senha, parametros.DescricaoEntrada)) return ERetorno.SenhaIncorreta;

            var condutorComIntervaloEVeiculoDiferenteDeFlex = parametros.Condutor.IntervaloAbastecimento != 0 &&
               parametros.Condutor.UltimoAbastecimento != -1 &&
               parametros.Condutor.UltimoAbastecimento < parametros.Condutor.IntervaloAbastecimento &&
               parametros.Veiculo.tipocomb_veiculo != 4;

            if (condutorComIntervaloEVeiculoDiferenteDeFlex && parametros.Veiculo.liberaVeiculo == 0)
                return ERetorno.TempoIntervaloCondutorExcedido;

            if (condutorComIntervaloEVeiculoDiferenteDeFlex && parametros.Veiculo.liberaVeiculo != 0)
                _veiculoService.AtualizarFlagLiberaVeiculo(parametros.Veiculo, parametros.BancoCliente);

            return VerificaCNHCondutor(parametros.Condutor, permissao, parametros.BancoCliente, parametros.Requisicao);
        }

        public bool ValidaSenha(Condutor condutor, string senha, string descricaoEntrada)
          => EManual(senha, descricaoEntrada) || ComparaVerificandoHASH(condutor.Senha, senha);

        public ERetorno VerificaCNHCondutor(Condutor condutor, PermissaoXCliente permissao, string database, Requisicao requisicao)
        {
            if (permissao != null && condutor.ValidadeCNH.AddDays(condutor.ToleranciaCnhVencida) < DateTime.Today && condutor.TipoRestricaoValidadeCnh)
                return ERetorno.CNHVencida;

            return ERetorno.EmProcesso;
        }

        public static bool ComparaVerificandoHASH(string value, string toCompare)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(toCompare))
                return false;

            if (!IsHash(value))
                value = GetMD5Hash(value);

            if (!IsHash(toCompare))
                toCompare = GetMD5Hash(toCompare);

            return value.ToLower() == toCompare.ToLower();
        }

        public static string GetMD5Hash(string input)
        {
            // step 1, calculate MD5 hash from input
            MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
            byte[] hash = md5.ComputeHash(inputBytes);

            // step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("X2"));
            }
            return sb.ToString();
        }

        public static bool IsHash(string value)
        {
            Regex r = new Regex("[0-9a-fA-F]{32}");
            return r.IsMatch(value);
        }

        private bool EManual(string senha, string descricaoEntrada)
         => senha == "998877" && descricaoEntrada == "MANUAL";

        private ERetorno ValidacaoSenhaVazia(Condutor condutor, string senha, string bancoCliente)
        {
            var validacaoSenhaVazia = condutor.ValidacaoCondutorSenhaVazia(senha);

            if (validacaoSenhaVazia != null) return validacaoSenhaVazia.Value;

            _condutorRepository.CadastrarSenha(condutor, senha, bancoCliente);

            return ERetorno.EmProcesso;
        }
    }
}
