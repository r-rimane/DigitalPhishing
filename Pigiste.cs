using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetDigitalPhishing
{
    class Pigiste
    {
        #region Propriétés
        private string contratCadre;

		

		private string numSecu;

		

		private string mail;

		

		private string ville;

		

		private	string cp;

		

		private string adresse;

		

		private string prenom;

		

		private string nom;

		

		private int num;

		
        #endregion
        #region Méthodes
        public string NumSecu
        {
            get { return numSecu; }
            set { numSecu = value; }
        }
        public string ContratCadre
        {
            get { return contratCadre; }
            set { contratCadre = value; }
        }
        public string Mail
        {
            get { return mail; }
            set { mail = value; }
        }
        public string Ville
        {
            get { return ville; }
            set { ville = value; }
        }
        public string Cp
        {
            get { return cp; }
            set { cp = value; }
        }
        public string Adresse
        {
            get { return adresse; }
            set { adresse = value; }
        }
        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
        public int Num
        {
            get { return num; }
            set { num = value; }
        }
        public Pigiste(int num, string nom, string prenom, string adresse, string cp, string ville, string mail, string numsecu, string contratcadre)
		{
			this.num = num;
			this.nom = nom;
			this.prenom = prenom;
			this.adresse = adresse;
			this.cp = cp;
			this.adresse = adresse;
			this.ville = ville;
			this.mail = mail;
			this.numSecu = numsecu;
			this.contratCadre = contratcadre;
		}
        #endregion 

    }
}
