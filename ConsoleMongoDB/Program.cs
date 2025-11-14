
//CRIANDO A CONEXAÇÃO COM O BANCO
using MongoDB.Driver;

var client = new MongoClient("mongodb+srv://***:*****@***.pgeg0fw.mongodb.net/"); //ajustar conforme link da cluster

var database = client.GetDatabase("InterAcao");  //use nomedobanco

var collection = database.GetCollection<User>("Usuarios");


//CRIANDO UM ÚNICO USUÁRIO
var usuarioUnico = new User("José", "123@mudar");

collection.InsertOne(usuarioUnico);


// CRIANDO UMA LISTA DE USUÁRIOS - Diversas Inserções
var usuariosNovos = new List<User>();

usuariosNovos.Add(new User("Maria", "123@mudar"));
usuariosNovos.Add(new User("João", "123@mudar"));
usuariosNovos.Add(new User("Ana", "123@mudar"));

collection.InsertMany(usuariosNovos);


//BUSCA DE TODOS OS USUÁRIOS - Uso da função lambda: True =  Todo documento registrado será apresentado
var usuarios = collection.Find(_ => true).ToList();

foreach (var user in usuarios)
{
    Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
    Console.WriteLine(user);
}


//BUSCA DE UM USUÁRIO - A partir do login cadastrado (Modo Sincrono - Espera a resposta da busca, para seguir para o próximo comando)
var usuario1 = collection.Find(x => x.Login == "José").FirstOrDefault();
Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=\n" + usuario1);


//BUSCA DE UM USUÁRIO - A partir do login cadastrado (Modo Assincrono - Não espera a resposta da busca, para seguir para o próximo comando)
var usuario2 = await collection.FindAsync(x => x.IsActive == true).Result.ToListAsync();
foreach (var user2 in usuario2)
{
    Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
    Console.WriteLine(user2);
}


//BUSCA DA QUANTIDADE DE DOCUMENTOS CADASTRADOS
var usuario3 = collection.Find(x => true).ToList();
Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=\n" + usuario3.Count());


//REALIZANDO REPLACE NO BANCO
var usuario4 = collection.Find(x => x.Id == "69173937546b01d50d57dcfa").FirstOrDefault();
Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=\n" +
                  "Chegou do banco: " + usuario4);

usuario4.Password = "456@mudar";  //troca na memoria
collection.ReplaceOne(x => x.Id == usuario4.Id, usuario4);  //salva no banco a troca
Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=\n" + usuario4);


//REALIZANDO UPDATE NO BANCO
collection.UpdateOne(
    x => x.Id == "69173937546b01d50d57dcfb",
    Builders<User>.Update.Set(x => x.Password, "789@mudar")
);

Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
Console.WriteLine(collection.Find(x => x.Id == "69173937546b01d50d57dcfb").FirstOrDefault());


//REALIZANDO DELETE NO BANCO
collection.DeleteOne(x => x.Id == "69173937546b01d50d57dcfb");