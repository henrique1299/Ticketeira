namespace Gateway.Contatos
{
    public class Email
    {

        private string email;
        private bool verified;

        public Email()
        {
            this.verified = false;
        }

        public string getEmail()
        {
            return this.email;
        }

        public bool is_verified()
        {
            return this.verified;
        }
    }
}
