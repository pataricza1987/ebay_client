using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Ebay_Kliens_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ip = "127.0.0.1";
            int port = 4321;
            TcpClient client = new TcpClient(ip, port);
            StreamReader r = new StreamReader(client.GetStream(), Encoding.UTF8);
            StreamWriter w = new StreamWriter(client.GetStream(), Encoding.UTF8);
            try
            {
                Console.WriteLine(r.ReadLine());
            }
            catch(IOException ex)
            {
                Console.WriteLine("A szerver bezárta a kapcsolatot");
                return;
            }

            string command = string.Empty;
            string response;
            while (command != "BYE") 
            {
                try
                {
                    Console.WriteLine("Írd be a parancsot");
                    command = Console.ReadLine();

                    w.WriteLine(command);
                    w.Flush();
                    response = r.ReadLine();
                    Console.WriteLine(response);
                    if (response == "OK*") 
                    {
                        while (response != "OK!") 
                        {
                            response = r.ReadLine();
                            Console.WriteLine(response);
                        }
                    }
                }
                catch (IOException ex)
                {
                    Console.WriteLine("A szerver bezárta a kapcsolatot - IOException");
                    break;
                }
                catch (SocketException ex) 
                {
                    Console.WriteLine("A szerver bezárta a kapcsolatot - SocketException");
                    break;
                }
            }
        }
    }
}
