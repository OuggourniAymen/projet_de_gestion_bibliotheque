using System;

namespace GestionBibliotheque
{
    /// <summary>
    /// Exception levée quand une règle de gestion n'est pas respectée.
    /// Son message est destiné à l'utilisateur (il est affiché tel quel).
    /// </summary>
    public class RegleMetierException : Exception
    {
        public RegleMetierException(string message) : base(message)
        {
        }
    }
}
