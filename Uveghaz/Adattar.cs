using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{
	internal class Adattar
	{
		List<NovenyFaj> novenyek;
		public UveghazRacs racs;
		List<Kezelo> kezelok;
		public Adattar()
		{
			this.kezelok = new List<Kezelo>() { new Kezelo("Gipsz Jakab","GJ",Szerepkor.Kertesz), new Kezelo("Aranka","AR",Szerepkor.Admin)};
			this.novenyek = new List<NovenyFaj>();
			this.racs = new UveghazRacs(4);
			racs.Parcellazas();

		}
		public void ujNoveny(NovenyFaj noveny)
		{
			novenyek.Add(noveny);
		}
		public void novenyLista()
		{
			foreach (var item in novenyek)
			{
				Console.WriteLine(item);
			}
		}
		public void Ultetes()
		{
			racs.Ultetes(novenyek);
		}

	}
}
