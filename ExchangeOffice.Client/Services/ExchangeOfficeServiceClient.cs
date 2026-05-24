using System;
using System.ServiceModel;
using ExchangeOffice.Contracts.Interfaces;

namespace ExchangeOffice.Client.Services
{
    public class ExchangeOfficeServiceClient : IDisposable
    {
        private readonly ChannelFactory<IExchangeOfficeService> _channelFactory;
        private IExchangeOfficeService _client;
        private readonly object _lock = new object();

        public ExchangeOfficeServiceClient()
        {
            var binding = new BasicHttpBinding();
            binding.MaxReceivedMessageSize = 65536;
            binding.ReaderQuotas.MaxStringContentLength = 65536;

            var endpoint = new EndpointAddress("http://localhost:8733/ExchangeOffice/Service/");
            _channelFactory = new ChannelFactory<IExchangeOfficeService>(binding, endpoint);
        }

        public IExchangeOfficeService Client
        {
            get
            {
                lock (_lock)
                {
                    if (_client == null)
                    {
                        _client = _channelFactory.CreateChannel();
                        ((IClientChannel)_client).Faulted += OnChannelFaulted;
                    }
                    return _client;
                }
            }
        }

        private void OnChannelFaulted(object sender, EventArgs e)
        {
            lock (_lock)
            {
                if (_client != null)
                {
                    ((IClientChannel)_client).Abort();
                    _client = null;
                }
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                if (_client != null)
                {
                    if (((IClientChannel)_client).State != CommunicationState.Faulted)
                    {
                        try
                        {
                            ((IClientChannel)_client).Close();
                        }
                        catch
                        {
                            ((IClientChannel)_client).Abort();
                        }
                    }
                    else
                    {
                        ((IClientChannel)_client).Abort();
                    }
                    _client = null;
                }

                if (_channelFactory != null)
                {
                    if (_channelFactory.State != CommunicationState.Faulted)
                    {
                        try
                        {
                            _channelFactory.Close();
                        }
                        catch
                        {
                            _channelFactory.Abort();
                        }
                    }
                    else
                    {
                        _channelFactory.Abort();
                    }
                }
            }
        }
    }
}
