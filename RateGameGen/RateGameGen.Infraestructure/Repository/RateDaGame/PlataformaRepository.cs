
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
 * Clase Plataforma:
 *
 */

namespace RateGameGen.Infraestructure.Repository.RateDaGame
{
public partial class PlataformaRepository : BasicRepository, IPlataformaRepository
{
public PlataformaRepository() : base ()
{
}


public PlataformaRepository(GenericSessionCP sessionAux) : base (sessionAux)
{
}


public void setSessionCP (GenericSessionCP session)
{
        sessionInside = false;
        this.session = (ISession)session.CurrentSession;
}


public PlataformaEN ReadOIDDefault (int id
                                    )
{
        PlataformaEN plataformaEN = null;

        try
        {
                SessionInitializeTransaction ();
                plataformaEN = (PlataformaEN)session.Get (typeof(PlataformaNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return plataformaEN;
}

public System.Collections.Generic.IList<PlataformaEN> ReadAllDefault (int first, int size)
{
        System.Collections.Generic.IList<PlataformaEN> result = null;
        try
        {
                using (ITransaction tx = session.BeginTransaction ())
                {
                        if (size > 0)
                                result = session.CreateCriteria (typeof(PlataformaNH)).
                                         SetFirstResult (first).SetMaxResults (size).List<PlataformaEN>();
                        else
                                result = session.CreateCriteria (typeof(PlataformaNH)).List<PlataformaEN>();
                }
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in PlataformaRepository.", ex);
        }

        return result;
}

// Modify default (Update all attributes of the class)

public void ModifyDefault (PlataformaEN plataforma)
{
        try
        {
                SessionInitializeTransaction ();
                PlataformaNH plataformaNH = (PlataformaNH)session.Load (typeof(PlataformaNH), plataforma.Id);

                plataformaNH.Nombre = plataforma.Nombre;


                session.Update (plataformaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in PlataformaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}


public int New_ (PlataformaEN plataforma)
{
        PlataformaNH plataformaNH = new PlataformaNH (plataforma);

        try
        {
                SessionInitializeTransaction ();
                if (plataforma.Juego != null) {
                        for (int i = 0; i < plataforma.Juego.Count; i++) {
                                plataforma.Juego [i] = (RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN)session.Load (typeof(RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN), plataforma.Juego [i].Id);
                                plataforma.Juego [i].Plataforma.Add (plataformaNH);
                        }
                }

                session.Save (plataformaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in PlataformaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return plataformaNH.Id;
}

public void Modify (PlataformaEN plataforma)
{
        try
        {
                SessionInitializeTransaction ();
                PlataformaNH plataformaNH = (PlataformaNH)session.Load (typeof(PlataformaNH), plataforma.Id);

                plataformaNH.Nombre = plataforma.Nombre;

                session.Update (plataformaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in PlataformaRepository.", ex);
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
                PlataformaNH plataformaNH = (PlataformaNH)session.Load (typeof(PlataformaNH), id);
                session.Delete (plataformaNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in PlataformaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}

//Sin e: ReadOID
//Con e: PlataformaEN
public PlataformaEN ReadOID (int id
                             )
{
        PlataformaEN plataformaEN = null;

        try
        {
                SessionInitializeTransaction ();
                plataformaEN = (PlataformaEN)session.Get (typeof(PlataformaNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return plataformaEN;
}

public System.Collections.Generic.IList<PlataformaEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<PlataformaEN> result = null;
        try
        {
                SessionInitializeTransaction ();
                if (size > 0)
                        result = session.CreateCriteria (typeof(PlataformaNH)).
                                 SetFirstResult (first).SetMaxResults (size).List<PlataformaEN>();
                else
                        result = session.CreateCriteria (typeof(PlataformaNH)).List<PlataformaEN>();
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in PlataformaRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return result;
}
}
}
