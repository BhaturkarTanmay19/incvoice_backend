using Invoice_Application.Model;
using Invoice_Application.ClientDBO;
namespace Invoice_Application.Service
{

    public class ClientService
    {
        public bool AddClient(ClientModel model)
        {
            ClientDBOClass clientDBO = new ClientDBOClass();

            return clientDBO.AddClientToDB(model);
        }

        public List<ClientModel> GetClientListFromDB()
        {
            ClientDBOClass clientDBO = new ClientDBOClass();
            return clientDBO.GetClientListFromDB();
        }

        public bool UdpateClientInDB(string id, ClientModel model)
        {
            ClientDBOClass clientDBO = new ClientDBOClass();
            return clientDBO.UpdateClientInDB(id, model);
            
        }
        public bool DeleteClientFromDB(string id)
        {
            ClientDBOClass clientDBO = new ClientDBOClass();
            return clientDBO.DeleteClientFromDB(id);
        }
    }
}

