using System;
using System.Windows.Forms;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT2 (BF-11) : repère l'activité de l'utilisateur dans TOUTE l'appli.
    /// On l'installe une seule fois avec Application.AddMessageFilter : chaque
    /// message Windows passe par ici avant d'arriver au bon formulaire, donc pas
    /// besoin d'abonner chaque fenêtre aux événements souris / clavier.
    /// On ne bloque jamais le message (PreFilterMessage renvoie toujours false).
    /// </summary>
    public sealed class FiltreActivite : IMessageFilter
    {
        // Codes des messages Windows qui nous intéressent.
        private const int WM_KEYDOWN       = 0x0100;
        private const int WM_SYSKEYDOWN    = 0x0104;
        private const int WM_MOUSEMOVE     = 0x0200;
        private const int WM_LBUTTONDOWN   = 0x0201;
        private const int WM_RBUTTONDOWN   = 0x0204;
        private const int WM_MBUTTONDOWN   = 0x0207;
        private const int WM_MOUSEWHEEL    = 0x020A;

        // Windows renvoie parfois un WM_MOUSEMOVE sans que la souris ait bougé
        // (une fenêtre qui s'ouvre sous le curseur par exemple). On garde la
        // dernière position pour ne compter que les vrais déplacements.
        private IntPtr _dernierePositionSouris = IntPtr.Zero;

        public bool PreFilterMessage(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_MOUSEMOVE:
                    if (m.LParam != _dernierePositionSouris)
                    {
                        _dernierePositionSouris = m.LParam;
                        SessionCourante.Instance.EnregistrerActivite();
                    }
                    break;

                case WM_KEYDOWN:
                case WM_SYSKEYDOWN:
                case WM_LBUTTONDOWN:
                case WM_RBUTTONDOWN:
                case WM_MBUTTONDOWN:
                case WM_MOUSEWHEEL:
                    SessionCourante.Instance.EnregistrerActivite();
                    break;
            }

            // false = on laisse le message continuer normalement.
            return false;
        }
    }
}
