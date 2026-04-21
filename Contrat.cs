using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetDigitalPhishing
{
    class Contrat
    {
        #region Propriétés
        private int num;

		

		private string lettreAccord;

		

		private int etat;

		

		private int agessa;

		

		private int facture;

		

		private int montant;

		

		private double montantN;

		

		private string datePaiement;

		

		private Pigiste lePigiste;

		

		private Magazine leMagazine;

		
        #endregion
        #region Méthodes
        public int Num
        {
            get { return num; }
            set { num = value; }
        }
        public string LettreAccord
        {
            get { return lettreAccord; }
            set { lettreAccord = value; }
        }
        public int Etat
        {
            get { return etat; }
            set { etat = value; }
        }
        public int Agessa
        {
            get { return agessa; }
            set { agessa = value; }
        }
        public int Facture
        {
            get { return facture; }
            set { facture = value; }
        }
        public int Montant
        {
            get { return montant; }
            set { montant = value; }
        }
        public double MontantN
        {
            get { return montantN; }
            set { montantN = value; }
        }
        public string DatePaiement
        {
            get { return datePaiement; }
            set { datePaiement = value; }
        }
        public Pigiste LePigiste
        {
            get { return lePigiste; }
            set { lePigiste = value; }
        }
        public Magazine LeMagazine
        {
            get { return leMagazine; }
            set { leMagazine = value; }
        }
        public Contrat(int num, string lettreaccord, int etat, int agessa, int facture, int montant, double montantn, string datepaiement, Pigiste lepigiste, Magazine lemagazine)
		{
			this.num = num;
			this.lettreAccord = lettreaccord;
			this.etat = etat;
			this.agessa = agessa;
			this.facture = facture;
			this.montant = montant;
			this.montantN = montantn;
			this.datePaiement = datepaiement;
			this.lePigiste = lepigiste;
			this.leMagazine = lemagazine;
		}
        #endregion
    }
}
