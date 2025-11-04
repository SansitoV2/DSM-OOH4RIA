
using System;
using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.CP.RateDaGame;

namespace RateGameGen.ApplicationCore.IRepository.RateDaGame
{
public partial interface IAdminRepository
{
void setSessionCP (GenericSessionCP session);

AdminEN ReadOIDDefault (int id
                        );

void ModifyDefault (AdminEN admin);

System.Collections.Generic.IList<AdminEN> ReadAllDefault (int first, int size);



int New_ (AdminEN admin);

void Modify (AdminEN admin);


void Destroy (int id
              );


AdminEN ReadOID (int id
                 );


System.Collections.Generic.IList<AdminEN> ReadAll (int first, int size);
}
}
