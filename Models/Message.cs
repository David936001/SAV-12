using System;

namespace VeloShop.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int ExpediteurId { get; set; }

        public int DestinataireId { get; set; }

        public string Contenu { get; set; } = "";

        public DateTime DateEnvoi { get; set; } = DateTime.Now;

        public bool Lu { get; set; } = false;

        // Propriétés d'affichage (remplies lors de la lecture en base, pas stockées)
        public string NomExpediteur { get; set; } = "";

        // Pratique pour l'affichage dans le chat
        public string DateEnvoiString => DateEnvoi.ToString("dd/MM/yyyy HH:mm");
    }
}