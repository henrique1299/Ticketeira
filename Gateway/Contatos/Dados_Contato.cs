using Gateway.Contatos;

namespace Gateway
{
    public class Dados_Contato
    {

        private Email email;
        private Telefone telefone;

        public Dados_Contato()
        {

        }

        public string getEmail()
        {
            return email.getEmail();
        }   

        public bool is_verified()
        {
            return email.is_verified();
        }
    }
}
