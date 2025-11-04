
using System;
using System.Text;
using RateGameGen.ApplicationCore.CEN.RateDaGame;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Criterion;
using NHibernate.Exceptions;
using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.Exceptions;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;
using RateGameGen.ApplicationCore.CP.RateDaGame;
using RateGameGen.Infraestructure.EN.RateDaGame;


/*
 * Clase Lista:
 *
 */

namespace RateGameGen.Infraestructure.Repository.RateDaGame
{
public partial class ListaRepository : BasicRepository, IListaRepository
{
public ListaRepository() : base ()
{
}


public ListaRepository(GenericSessionCP sessionAux) : base (sessionAux)
{
}


public void setSessionCP (GenericSessionCP session)
{
        sessionInside = false;
        this.session = (ISession)session.CurrentSession;
}


public ListaEN ReadOIDDefault (int id
                               )
{
        ListaEN listaEN = null;

        try
        {
                SessionInitializeTransaction ();
                listaEN = (ListaEN)session.Get (typeof(ListaNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return listaEN;
}

public System.Collections.Generic.IList<ListaEN> ReadAllDefault (int first, int size)
{
        System.Collections.Generic.IList<ListaEN> result = null;
        try
        {
                using (ITransaction tx = session.BeginTransaction ())
                {
                        if (size > 0)
                                result = session.CreateCriteria (typeof(ListaNH)).
                                         SetFirstResult (first).SetMaxResults (size).List<ListaEN>();
                        else
                                result = session.CreateCriteria (typeof(ListaNH)).List<ListaEN>();
                }
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in ListaRepository.", ex);
        }

        return result;
}

// Modify default (Update all attributes of the class)

public void ModifyDefault (ListaEN lista)
{
        try
        {
                SessionInitializeTransaction ();
                ListaNH listaNH = (ListaNH)session.Load (typeof(ListaNH), lista.Id);


                listaNH.Nombre = lista.Nombre;


                session.Update (listaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in ListaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}


public int New_ (ListaEN lista)
{
        ListaNH listaNH = new ListaNH (lista);

        try
        {
                SessionInitializeTransaction ();
                if (lista.Usuario != null) {
                        // Argumento OID y no colección.
                        listaNH
                        .Usuario = (RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN)session.Load (typeof(RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN), lista.Usuario.Id);

                        listaNH.Usuario.Lista
                        .Add (listaNH);
                }
                if (lista.Juego != null) {
                        for (int i = 0; i < lista.Juego.Count; i++) {
                                lista.Juego [i] = (RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN)session.Load (typeof(RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN), lista.Juego [i].Id);
                                lista.Juego [i].Lista.Add (listaNH);
                        }
                }

                session.Save (listaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in ListaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return listaNH.Id;
}

public void Modify (ListaEN lista)
{
        try
        {
                SessionInitializeTransaction ();
                ListaNH listaNH = (ListaNH)session.Load (typeof(ListaNH), lista.Id);

                listaNH.Nombre = lista.Nombre;

                session.Update (listaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in ListaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}
public void Destroy (int id
                     )
{
        try
        {
                SessionInitializeTransaction ();
                ListaNH listaNH = (ListaNH)session.Load (typeof(ListaNH), id);
                session.Delete (listaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in ListaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}

//Sin e: ReadOID
//Con e: ListaEN
public ListaEN ReadOID (int id
                        )
{
        ListaEN listaEN = null;

        try
        {
                SessionInitializeTransaction ();
                listaEN = (ListaEN)session.Get (typeof(ListaNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return listaEN;
}

public System.Collections.Generic.IList<ListaEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<ListaEN> result = null;
        try
        {
                SessionInitializeTransaction ();
                if (size > 0)
                        result = session.CreateCriteria (typeof(ListaNH)).
                                 SetFirstResult (first).SetMaxResults (size).List<ListaEN>();
                else
                        result = session.CreateCriteria (typeof(ListaNH)).List<ListaEN>();
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in ListaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return result;
}
}
}
