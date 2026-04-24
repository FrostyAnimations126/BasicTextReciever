using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
namespace BasicTextReciever {
	internal class Program {
		static void Main(string[] args) {
			Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			ushort port = 4444;
			if(args.Length>0)
				ushort.TryParse(args[0], out port);
			s.Bind(new System.Net.IPEndPoint(System.Net.IPAddress.Any, port));
			s.Listen(1);
			s.Blocking = true;
			while (true) {
				Console.Clear();
				Console.WriteLine($"(BTR :{port})");
				Socket client = s.Accept();
				client.Blocking = true;	
				NetworkStream stream = new NetworkStream(client);
				StreamReader reader = new StreamReader(stream, Encoding.Unicode, false);

				char c;
				try {
					while ((c = (char)reader.Read()) != 0xFFFF) {
						Console.Write(c);
					}
				}catch(IOException){
					reader.Close();
					stream.Close();
					client.Close();
				}
			}
		}
	}
}
