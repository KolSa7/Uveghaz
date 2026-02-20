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
		public Adattar()
		{
			this.novenyek = new List<NovenyFaj>();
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


	}
}
