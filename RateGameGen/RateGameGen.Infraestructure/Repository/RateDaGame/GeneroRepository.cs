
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
 * Clase Genero:
 *
 */

namespace RateGameGen.Infraestructure.Repository.RateDaGame
{
public partial class GeneroRepository : BasicRepository, IGeneroRepository
{
public GeneroRepository() : base ()
{
}


public GeneroRepository(GenericSessionCP sessionAux) : base (sessionAux)
{
}


public void setSessionCP (GenericSessionCP session)
{
        sessionInside = false;
        this.session = (ISession)session.CurrentSession;
}


public GeneroEN ReadOIDDefault (int id
                                )
{
        GeneroEN generoEN = null;

        try
        {
                SessionInitializeTransaction ();
                generoEN = (GeneroEN)session.Get (typeof(GeneroNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return generoEN;
}

public System.Collections.Generic.IList<GeneroEN> ReadAllDefault (int first, int size)
{
        System.Collections.Generic.IList<GeneroEN> result = null;
        try
        {
                using (ITransaction tx = session.BeginTransaction ())
                {
                        if (size > 0)
                                result = session.CreateCriteria (typeof(GeneroNH)).
                                         SetFirstResult (first).SetMaxResults (size).List<GeneroEN>();
                        else
                                result = session.CreateCriteria (typeof(GeneroNH)).List<GeneroEN>();
                }
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in GeneroRepository.", ex);
        }

        return result;
}

// Modify default (Update all attributes of the class)

public void ModifyDefault (GeneroEN genero)
{
        try
        {
                SessionInitializeTransaction ();
                GeneroNH generoNH = (GeneroNH)session.Load (typeof(GeneroNH), genero.Id);

                generoNH.Nombre = genero.Nombre;


                session.Update (generoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in GeneroRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}


public int New_ (GeneroEN genero)
{
        GeneroNH generoNH = new GeneroNH (genero);

        try
        {
                SessionInitializeTransaction ();
                if (genero.Juego != null) {
                        for (int i = 0; i < genero.Juego.Count; i++) {
                                genero.Juego [i] = (RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN)session.Load (typeof(RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN), genero.Juego [i].Id);
                                genero.Juego [i].Genero.Add (generoNH);
                        }
                }

                session.Save (generoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in GeneroRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return generoNH.Id;
}

public void Modify (GeneroEN genero)
{
        try
        {
                SessionInitializeTransaction ();
                GeneroNH generoNH = (GeneroNH)session.Load (typeof(GeneroNH), genero.Id);

                generoNH.Nombre = genero.Nombre;

                session.Update (generoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in GeneroRepository.", ex);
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
                GeneroNH generoNH = (GeneroNH)session.Load (typeof(GeneroNH), id);
                session.Delete (generoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in GeneroRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}

//Sin e: ReadOID
//Con e: GeneroEN
public GeneroEN ReadOID (int id
                         )
{
        GeneroEN generoEN = null;

        try
        {
                SessionInitializeTransaction ();
                generoEN = (GeneroEN)session.Get (typeof(GeneroNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return generoEN;
}

public System.Collections.Generic.IList<GeneroEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<GeneroEN> result = null;
        try
        {
                SessionInitializeTransaction ();
                if (size > 0)
                        result = session.CreateCriteria (typeof(GeneroNH)).
                                 SetFirstResult (first).SetMaxResults (size).List<GeneroEN>();
                else
                        result = session.CreateCriteria (typeof(GeneroNH)).List<GeneroEN>();
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in GeneroRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return result;
}
}
}
