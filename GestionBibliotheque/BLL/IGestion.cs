namespace GestionBibliotheque
{
    /// <summary>
    /// Interface commune aux classes métier qui gèrent un CRUD complet
    /// (membres, auteurs, catégories, livres).
    /// </summary>
    public interface IGestion<T>
    {
        void Ajouter(T element);
        void Modifier(T element);
        void Supprimer(int id);
    }
}
