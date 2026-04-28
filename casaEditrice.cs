using System;
using System.Collections.Generic;
public class Rivista
{
    public string Titolo;
    public string Ambito;
    public string Periodicita;
    public double Prezzo;
    public int Anno;
}

public class Abbonato
{
    public string Nome;
    public string Cognome;
    public string Telefono;
    public string Email;
    public string Genere;
    public string Nazione;
}

public class Abbonamento
{
    public Abbonato Abbonato;
    public Rivista Rivista;
    public DateTime Inizio;
    public int Durata; 

    public DateTime Scadenza()
    {
        return Inizio.AddYears(Durata);
    }
}

public class Istituto
{
    public string Nome;
    public string Nazione;
    public string Recapito;
}

public class Ordine
{
    public Istituto Istituto;
    public Rivista Rivista;
    public int Quantita;
    public DateTime Data;
}
public class Gestione
{
    public List<Abbonamento> abbonamenti = new List<Abbonamento>();
    public List<Ordine> ordini = new List<Ordine>();
    public List<Rivista> riviste = new List<Rivista>();

    public List<Abbonamento> Scadenze(int mese, int anno)
    {
        List<Abbonamento> risultato = new List<Abbonamento>();

        foreach (var a in abbonamenti)
        {
            DateTime scad = a.Scadenza();

            if (scad.Month == mese && scad.Year == anno)
            {
                risultato.Add(a);
            }
        }

        return risultato;
    }
    public bool Rinnovato(Abbonamento abb)
    {
        foreach (var a in abbonamenti)
        {
            if (a.Abbonato == abb.Abbonato &&
                a.Rivista == abb.Rivista &&
                a.Inizio > abb.Scadenza())
            {
                return true;
            }
        }

        return false;
    }
    public List<Abbonamento> NonRinnovati(int mese, int anno)
    {
        List<Abbonamento> risultato = new List<Abbonamento>();

        foreach (var a in abbonamenti)
        {
            DateTime scad = a.Scadenza();

            if (scad.Month == mese && scad.Year == anno)
            {
                if (!Rinnovato(a))
                {
                    risultato.Add(a);
                }
            }
        }

        return risultato;
    }
    public double Totale(Istituto ist, int anno)
    {
        double totale = 0;

        foreach (var o in ordini)
        {
            if (o.Istituto == ist && o.Data.Year == anno)
            {
                totale += o.Quantita * o.Rivista.Prezzo;
            }
        }

        return totale;
    }
    public Rivista PiuCostosa()
    {
        Rivista max = null;

        foreach (var r in riviste)
        {
            if (max == null || r.Prezzo > max.Prezzo)
            {
                max = r;
            }
        }

        return max;
    }

    public List<Rivista> CercaRiviste(int anno, string ambito)
    {
        List<Rivista> risultato = new List<Rivista>();

        foreach (var r in riviste)
        {
            if (r.Anno == anno && r.Ambito == ambito)
            {
                risultato.Add(r);
            }
        }

        return risultato;
    }
}