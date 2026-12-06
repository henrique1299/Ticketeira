namespace Gateway.Clientes
{
    public class Cliente
    {

        public string id;
        public Dados_Cliente dados;

        public Cliente()
        {

        }

        public string getEmail()
        {
            return dados.getEmail();
        }

        public bool is_verified()
        {
            return dados.is_verified();
        }
    }
}
