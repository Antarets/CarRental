using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAppRental.Models;

namespace WebAppRental.Services
{
    public class ClientService
    {
        private List<Client> clients = new List<Client>();

        public void AddClient(Client client) => clients.Add(client);
        public IEnumerable<Client> GetAllClients() => clients;
    }
}
