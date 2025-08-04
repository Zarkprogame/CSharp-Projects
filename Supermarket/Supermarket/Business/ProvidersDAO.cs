using Supermarket.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Business
{
    internal class ProvidersDAO
    {
        private readonly Dictionary<int, Providers> ProvidersList;
        private static int ProvidersSec;
        public ProvidersDAO() {
            ProvidersList = new Dictionary<int, Providers>();
            ProvidersSec = 0;
        }
        public bool AddProvider(Providers provider)
        {
            try
            {
                provider.Nit = ++ProvidersSec;
                ProvidersList.Add((int)provider.Nit, provider);
            }
            catch (ArgumentException)
            {
                return false;
            }
            return true;
        }
        public bool RemoveProvider(int id)
        {
            bool idExists = ProvidersList.ContainsKey(id);
            if (idExists)
            {
                ProvidersList.Remove(id);
                return true;
            }
            return false;
        }
        public Providers GetProvider(int id)
        {
            bool idExists = ProvidersList.ContainsKey(id);
            if (idExists)
            {
                Providers provider = ProvidersList[id];
                return provider;
            }
            return null;
        }
        public bool UpdateProduct(int id, Providers provider)
        {
            bool idExists = ProvidersList.ContainsKey(id);
            if (idExists)
            {
                try
                {
                    ProvidersList[id] = provider;
                    return true;
                }
                catch (KeyNotFoundException)
                {
                    return false;
                }
            }
            return false;
        }
        public Dictionary<int, Providers> GetProviderList()
        {
            return ProvidersList;
        }
    }
}
