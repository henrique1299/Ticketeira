using Microsoft.AspNetCore.Mvc;
using Gateway.Clientes;
using Gateway.Pagamentos;

namespace Gateway.Eventos
{
    public class Ingresso
    {
        public DateTime? data_reserva;
        public Cliente? cliente;
        public Assento? assento;
        public Evento? evento;
        public Pagamento? pagamento;

        public Ingresso()
        {

        }
    }
}
