using Gateway.Contatos;
using Gateway.Enderecos;

namespace Gateway.Clientes
{
    public class Dados_Cliente
    {
        public string nome;
        public Dados_Login login;
        public Dados_Contato contato;
        public Endereco endereco;

        public Dados_Cliente()
        {

        }

        public string getEmail()
        {
            return contato.getEmail();
        }

        public bool is_verified()
        {
            return contato.is_verified();
        }
    }
}
