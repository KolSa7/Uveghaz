using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{
	internal class UveghazRacs
	{
		static Random rnd = new Random();
		int meret;
		Cella[,] racs;
		public UveghazRacs(int meret)
		{
			this.meret = meret;
			this.racs = new Cella[meret, meret];
		}

		public int Meret { get => meret; set => meret = value; }
		public void Parcellazas()
		{
			for (int i = 0; i < meret; i++)
			{
				for (int j = 0; j < meret; j++)
				{
					racs[i, j] = new Cella(i, j);
				}
			}
		}
		public void matrixKiir() {
			for (int i = 0; i < meret; i++)
			{
				Console.WriteLine("------------------------------------------------------------");
				for (int j = 0; j < meret; j++)
				{
					Console.Write(racs[i,j]+"\t");
				}
				Console.WriteLine();
				Console.WriteLine("------------------------------------------------------------");
			}
		}
		public void Ultetes(List<NovenyFaj> novenyek)
		{
			int index = 0;
			for (int i = 0; i < meret; i++)
			{
				for (int j = 0; j < meret; j++)
				{
					if (novenyek.Count>index)
					{
						racs[i, j].Telepit(novenyek[index++], rnd.Next(-1,15));
					}
				}
			}
		}
	}
}
