public class ClientController {
    public Client registerClient(){

        var client = new Client {
            idClient = 00,
            name = Carlos,
            phone = 11991362678,
            email = "carlos.bom@gmail.com",
            cpf = 64205393460
        };

        return client;
    }
}