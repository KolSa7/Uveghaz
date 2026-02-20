using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{
	internal class NovenyFaj
	{
		string nev;
		int nedvessegtartalom;
		int egeszsegSzint;
		int optialisSuruseg;

		public NovenyFaj(string nev, int optialisSuruseg)
		{
			this.nev = nev;
			this.optialisSuruseg = optialisSuruseg;
			this.nedvessegtartalom = 100;
			this.egeszsegSzint = 100;

		}

		public string Nev { get => nev; set => nev = value; }
		public int Nedvessegtartalom { get => nedvessegtartalom; set => nedvessegtartalom = value; }
		public int EgeszsegSzint { get => egeszsegSzint; set => egeszsegSzint = value; }
		public int OptialisSuruseg { get => optialisSuruseg; set => optialisSuruseg = value; }
		public string Azonosto
		{
			get
			{
				return this.Nev.Substring(0, 3);
			}
		}
		public override string ToString()
		{
			return $"Név:{this.nev}, Nedvesség:{this.nedvessegtartalom}, Egészségszint:{this.egeszsegSzint}, Ideális egyedszám:{this.optialisSuruseg}";
		}
		public override bool Equals(object obj)
		{
			obj = obj as NovenyFaj;
			if (this.nev==((NovenyFaj)(obj)).nev)
			{
				return true;
			}
			return false;
		}
	}
}
