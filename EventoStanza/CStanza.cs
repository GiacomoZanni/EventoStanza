using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventoStanza
{
    public class StanzaPienaEventAgs : EventArgs
    {
        public int numeropersoneattuale { get; }
        public DateTime oraevento { get; }

        public StanzaPienaEventAgs(int numeropersone)
        {
            numeropersoneattuale = numeropersone;
            oraevento = DateTime.Now;
        }
    }
    internal class CStanza
    {
        private int _numeropersone;
        private const int CAPACITA_MAX = 100;
        public event EventHandler<StanzaPienaEventAgs> StanzaPiena;

        public CStanza()
        {
            _numeropersone = 0;
        }

        public int NumeroPersone
        {
            get { return _numeropersone;}
            set
            {
                _numeropersone = value;
                Console.WriteLine($"Il numero di persone ora è: {_numeropersone}");
                if (_numeropersone >  CAPACITA_MAX )
                {
                    OnStanzaPiena(_numeropersone);
                }
            }
        }

        protected virtual void OnStanzaPiena( int personeineccesso )
        {
            if (StanzaPiena != null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("*EVENTO SOLLEVATO: Stanza piena");
                Console.ResetColor();

                StanzaPienaEventAgs args = new StanzaPienaEventAgs(personeineccesso);
                StanzaPiena.Invoke(this, args);
            }
        }
    }
}







