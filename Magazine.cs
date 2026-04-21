using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetDigitalPhishing
{
    class Magazine
    {
        #region Propriétés
        private int num;

		

		private string dateBouclage;

		

		private string dateSortie;

		

		private string datePaiement;

		

		private int budget;

		
        #endregion
        #region Méthodes
        public int Num
        {
            get { return num; }
            set { num = value; }
        }
        public string DateBouclage
        {
            get { return dateBouclage; }
            set { dateBouclage = value; }
        }
        public string DateSortie
        {
            get { return dateSortie; }
            set { dateSortie = value; }
        }
        public string DatePaiement
        {
            get { return datePaiement; }
            set { datePaiement = value; }
        }
        public int Budget
        {
            get { return budget; }
            set { budget = value; }
        }
        public Magazine(int num, string datebouclage, string datesortie, string datepaiement, int budget)
		{
			this.num = num;
			this.dateBouclage = datebouclage;
			this.dateSortie = datesortie;
			this.datePaiement = datepaiement;
			this.budget = budget;
		}
        #endregion
    }
}
