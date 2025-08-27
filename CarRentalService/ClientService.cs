using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalService
{
    public class ClientService
    {
        private List<Client> clients = new List<Client>();

        public void AddClient(Client client) => clients.Add(client);
        public IEnumerable<Client> GetAllClients() => clients;
    }
}
