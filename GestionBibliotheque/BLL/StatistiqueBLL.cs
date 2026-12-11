using System.Data;

namespace GestionBibliotheque
{
    /// <summary>F9 : chiffres du tableau de bord.</summary>
    public class StatistiqueBLL
    {
        private StatistiqueDAL dal = new StatistiqueDAL();

        public int NombreLivres() { return dal.NombreLivres(); }
        public int NombreMembres() { return dal.NombreMembres(); }
        public int NombreEmpruntsEnCours() { return dal.NombreEmpruntsEnCours(); }
        public int NombreEmpruntsEnRetard() { return dal.NombreEmpruntsEnRetard(); }
        public DataTable Top5Livres() { return dal.Top5Livres(); }
        public DataTable LivresParCategorie() { return dal.LivresParCategorie(); }
    }
}
