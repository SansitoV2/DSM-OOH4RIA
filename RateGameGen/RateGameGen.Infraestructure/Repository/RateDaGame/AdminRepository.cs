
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
 * Clase Admin:
 *
 */

namespace RateGameGen.Infraestructure.Repository.RateDaGame
{
public partial class AdminRepository : BasicRepository, IAdminRepository
{
public AdminRepository() : base ()
{
}


public AdminRepository(GenericSessionCP sessionAux) : base (sessionAux)
{
}


public void setSessionCP (GenericSessionCP session)
{
        sessionInside = false;
        this.session = (ISession)session.CurrentSession;
}


public AdminEN ReadOIDDefault (int id
                               )
{
        AdminEN adminEN = null;

        try
        {
                SessionInitializeTransaction ();
                adminEN = (AdminEN)session.Get (typeof(AdminNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return adminEN;
}

public System.Collections.Generic.IList<AdminEN> ReadAllDefault (int first, int size)
{
        System.Collections.Generic.IList<AdminEN> result = null;
        try
        {
                using (ITransaction tx = session.BeginTransaction ())
                {
                        if (size > 0)
                                result = session.CreateCriteria (typeof(AdminNH)).
                                         SetFirstResult (first).SetMaxResults (size).List<AdminEN>();
                        else
                                result = session.CreateCriteria (typeof(AdminNH)).List<AdminEN>();
                }
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in AdminRepository.", ex);
        }

        return result;
}

// Modify default (Update all attributes of the class)

public void ModifyDefault (AdminEN admin)
{
        try
        {
                SessionInitializeTransaction ();
                AdminNH adminNH = (AdminNH)session.Load (typeof(AdminNH), admin.Id);
                session.Update (adminNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in AdminRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}


public int New_ (AdminEN admin)
{
        AdminNH adminNH = new AdminNH (admin);

        try
        {
                SessionInitializeTransaction ();

                session.Save (adminNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in AdminRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return adminNH.Id;
}

public void Modify (AdminEN admin)
{
        try
        {
                SessionInitializeTransaction ();
                AdminNH adminNH = (AdminNH)session.Load (typeof(AdminNH), admin.Id);

                adminNH.Nombre = admin.Nombre;


                adminNH.Email = admin.Email;


                adminNH.Contrasenya = admin.Contrasenya;


                adminNH.Valoracion = admin.Valoracion;

                session.Update (adminNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in AdminRepository.", ex);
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
                AdminNH adminNH = (AdminNH)session.Load (typeof(AdminNH), id);
                session.Delete (adminNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in AdminRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}

//Sin e: ReadOID
//Con e: AdminEN
public AdminEN ReadOID (int id
                        )
{
        AdminEN adminEN = null;

        try
        {
                SessionInitializeTransaction ();
                adminEN = (AdminEN)session.Get (typeof(AdminNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return adminEN;
}

public System.Collections.Generic.IList<AdminEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<AdminEN> result = null;
        try
        {
                SessionInitializeTransaction ();
                if (size > 0)
                        result = session.CreateCriteria (typeof(AdminNH)).
                                 SetFirstResult (first).SetMaxResults (size).List<AdminEN>();
                else
                        result = session.CreateCriteria (typeof(AdminNH)).List<AdminEN>();
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is RateGameGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new RateGameGen.ApplicationCore.Exceptions.DataLayerException ("Error in AdminRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return result;
}
}
}
