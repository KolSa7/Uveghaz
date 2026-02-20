using System.Runtime.InteropServices;

namespace Uveghaz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Adattar adattar = new Adattar();
			NovenyFaj noveny1 = new NovenyFaj("Paradicsom", 4);
			NovenyFaj noveny2 = new NovenyFaj("Paprika", 3);
			NovenyFaj noveny3 = new NovenyFaj("Uborka", 5);
			NovenyFaj noveny4 = new NovenyFaj("Sárgarépa", 6);
			NovenyFaj noveny5 = new NovenyFaj("Burgonya", 4);
			NovenyFaj noveny6 = new NovenyFaj("Hagyma", 7);
			NovenyFaj noveny7 = new NovenyFaj("Fokhagyma", 8);
			NovenyFaj noveny8 = new NovenyFaj("Saláta", 5);
			NovenyFaj noveny9 = new NovenyFaj("Kukorica", 3);
			NovenyFaj noveny10 = new NovenyFaj("Borsó", 6);
			NovenyFaj noveny11 = new NovenyFaj("Bab", 5);
			NovenyFaj noveny12 = new NovenyFaj("Káposzta", 4);
			NovenyFaj noveny13 = new NovenyFaj("Karfiol", 4);
			NovenyFaj noveny14 = new NovenyFaj("Brokkoli", 4);
			NovenyFaj noveny15 = new NovenyFaj("Cukkini", 5);
			NovenyFaj noveny16 = new NovenyFaj("Spenót", 7);
			adattar.ujNoveny(noveny1);
			adattar.ujNoveny(noveny2);
			adattar.ujNoveny(noveny3);
			adattar.ujNoveny(noveny4);
			adattar.ujNoveny(noveny5);
			adattar.ujNoveny(noveny6);
			adattar.ujNoveny(noveny7);
			adattar.ujNoveny(noveny8);	
			adattar.ujNoveny(noveny9);
			adattar.ujNoveny(noveny10);
			adattar.ujNoveny(noveny11);
			adattar.ujNoveny(noveny12);
			adattar.ujNoveny(noveny13);
			adattar.ujNoveny(noveny14);
			adattar.ujNoveny(noveny15);
			adattar.ujNoveny(noveny16);
			adattar.novenyLista();
			adattar.racs.matrixKiir();
			adattar.Ultetes();
			adattar.racs.matrixKiir();

		}
    }
}
