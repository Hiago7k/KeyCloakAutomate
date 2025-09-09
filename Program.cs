namespace KeyCloakAutomate;
using System.IO;
public class  Program
{
    public static void Main()
    {
       Console.WriteLine("------KeyCloak------");
       Console.WriteLine("------Automate------");
        Console.WriteLine("\nExemplo: email@gmail.com,LastNme,FirstName,ID,Bypass");

        string path = @"C:\Users\hiago\Desktop\usuarios\";
        string fileNme = "KeyclokUsuario.csv";
        string filePath = path + fileNme;

        List<string> usuariosKeyCloak = new List<string>();

        if (File.Exists(filePath))
        {
            usuariosKeyCloak.AddRange(File.ReadAllLines(filePath));
        }

        while (true)
        {
            Console.WriteLine("\nEscolha uma Opcao");
            Console.WriteLine("1. Adicionar usuario");
            Console.WriteLine("2. Exportar Lista de Usuarios");

            string opcao = Console.ReadLine();

            switch (opcao) 
            {
                case "1":
                    Console.WriteLine("Digite as informacoes do usuario");
                    string usuario = Console.ReadLine();
                    if (!string.IsNullOrEmpty(usuario))
                    {
                        usuariosKeyCloak.Add(usuario);
                        Console.WriteLine("Usuario criado com Sucesso!");
                    }
                    break;
                case "2":
                    using (StreamWriter sw = new StreamWriter(filePath))
                    {
                        sw.WriteLine("email,LastName,FirstName,ID,Bypass");

                        foreach (string usuariokeycloak in usuariosKeyCloak)
                        {
                            sw.WriteLine(usuariokeycloak);
                        }
                    }
                    Console.WriteLine("Arquivo CSV criado com sucesso!");
                    return;
            }
        }
        
    }
}