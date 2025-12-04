/*
/*
/*
/*
using System.Collections.Generic;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Thirdweb.Unity.Examples
{
    [System.Serializable]
    public class WalletPanelUI
    {
        public string Identifier;
        public GameObject Panel;
        public Button Action1Button;
        public Button Action2Button;
        public Button Action3Button;
        public Button BackButton;
        public Button NextButton;
        public TMP_Text LogText;
        public TMP_InputField InputField;
        public Button InputFieldSubmitButton;
    }

    public class PlaygroundManager : MonoBehaviour
    {
        [field: SerializeField, Header("Wallet Options")]
        private ulong ActiveChainId = 421614;

        [field: SerializeField]
        private bool WebglForceMetamaskExtension = false;

        [field: SerializeField, Header("Connect Wallet")]
        private GameObject ConnectWalletPanel;

        [field: SerializeField]
        private Button PrivateKeyWalletButton;

        [field: SerializeField]
        private Button EcosystemWalletButton;

        [field: SerializeField]
        private Button WalletConnectButton;

        [field: SerializeField, Header("Wallet Panels")]
        private List<WalletPanelUI> WalletPanels;

        private ThirdwebChainData _chainDetails;

        private void Awake()
        {
            InitializePanels();
        }

        private async void Start()
        {
            try
            {
                _chainDetails = await Utils.GetChainMetadata(client: ThirdwebManager.Instance.Client, chainId: ActiveChainId);
            }
            catch
            {
                _chainDetails = new ThirdwebChainData()
                {
                    NativeCurrency = new ThirdwebChainNativeCurrency()
                    {
                        Decimals = 18,
                        Name = "ETH",
                        Symbol = "ETH"
                    }
                };
            }
        }

        private void InitializePanels()
        {
            CloseAllPanels();

            ConnectWalletPanel.SetActive(true);

            PrivateKeyWalletButton.onClick.RemoveAllListeners();
            PrivateKeyWalletButton.onClick.AddListener(() =>
            {
                var options = GetWalletOptions(WalletProvider.PrivateKeyWallet);
                ConnectWallet(options);
            });

            EcosystemWalletButton.onClick.RemoveAllListeners();
            EcosystemWalletButton.onClick.AddListener(() => InitializeEcosystemWalletPanel());

            WalletConnectButton.onClick.RemoveAllListeners();
            WalletConnectButton.onClick.AddListener(() =>
            {
                var options = GetWalletOptions(WalletProvider.WalletConnectWallet);
                ConnectWallet(options);
            });
        }

        private async void ConnectWallet(WalletOptions options)
        {
            // Connect the wallet

            var internalWalletProvider = options.Provider == WalletProvider.MetaMaskWallet ? WalletProvider.WalletConnectWallet : options.Provider;
            var currentPanel = WalletPanels.Find(panel => panel.Identifier == internalWalletProvider.ToString());

            Log(currentPanel.LogText, $"Connecting...");

            var wallet = await ThirdwebManager.Instance.ConnectWallet(options);

            // Initialize the wallet panel

            CloseAllPanels();

            // Setup actions

            ClearLog(currentPanel.LogText);
            currentPanel.Panel.SetActive(true);

            currentPanel.BackButton.onClick.RemoveAllListeners();
            currentPanel.BackButton.onClick.AddListener(InitializePanels);

            currentPanel.NextButton.onClick.RemoveAllListeners();
            currentPanel.NextButton.onClick.AddListener(InitializeContractsPanel);

            currentPanel.Action1Button.onClick.RemoveAllListeners();
            currentPanel.Action1Button.onClick.AddListener(async () =>
            {
                var address = await wallet.GetAddress();
                address.CopyToClipboard();
                Log(currentPanel.LogText, $"Address: {address}");
            });

            currentPanel.Action2Button.onClick.RemoveAllListeners();
            currentPanel.Action2Button.onClick.AddListener(async () =>
            {
                var message = "Hello World!";
                var signature = await wallet.PersonalSign(message);
                Log(currentPanel.LogText, $"Signature: {signature}");
            });

            currentPanel.Action3Button.onClick.RemoveAllListeners();
            currentPanel.Action3Button.onClick.AddListener(async () =>
            {
                LoadingLog(currentPanel.LogText);
                var balance = await wallet.GetBalance(chainId: ActiveChainId);
                var balanceEth = Utils.ToEth(wei: balance.ToString(), decimalsToDisplay: 4, addCommas: true);
                Log(currentPanel.LogText, $"Balance: {balanceEth} {_chainDetails.NativeCurrency.Symbol}");
            });
        }

        private WalletOptions GetWalletOptions(WalletProvider provider)
        {
            switch (provider)
            {
                case WalletProvider.PrivateKeyWallet:
                    return new WalletOptions(provider: WalletProvider.PrivateKeyWallet, chainId: ActiveChainId);
                case WalletProvider.EcosystemWallet:
                    var ecosystemWalletOptions = new EcosystemWalletOptions(ecosystemId: "ecosystem.the-bonfire", authprovider: AuthProvider.Google);
                    return new WalletOptions(provider: WalletProvider.EcosystemWallet, chainId: ActiveChainId, ecosystemWalletOptions: ecosystemWalletOptions);
                case WalletProvider.WalletConnectWallet:
                    var externalWalletProvider =
                        Application.platform == RuntimePlatform.WebGLPlayer && WebglForceMetamaskExtension ? WalletProvider.MetaMaskWallet : WalletProvider.WalletConnectWallet;
                    return new WalletOptions(provider: externalWalletProvider, chainId: ActiveChainId);
                default:
                    throw new System.NotImplementedException("Wallet provider not implemented for this example.");
            }
        }

        private void InitializeEcosystemWalletPanel()
        {
            var panel = WalletPanels.Find(walletPanel => walletPanel.Identifier == "EcosystemWallet_Authentication");

            CloseAllPanels();

            ClearLog(panel.LogText);
            panel.Panel.SetActive(true);

            panel.BackButton.onClick.RemoveAllListeners();
            panel.BackButton.onClick.AddListener(InitializePanels);

            // Email
            panel.Action1Button.onClick.RemoveAllListeners();
            panel.Action1Button.onClick.AddListener(() =>
            {
                InitializeEcosystemWalletPanel_Email();
            });

            // Phone
            panel.Action2Button.onClick.RemoveAllListeners();
            panel.Action2Button.onClick.AddListener(() =>
            {
                InitializeEcosystemWalletPanel_Phone();
            });

            // Socials
            panel.Action3Button.onClick.RemoveAllListeners();
            panel.Action3Button.onClick.AddListener(() =>
            {
                InitializeEcosystemWalletPanel_Socials();
            });
        }

        private void InitializeEcosystemWalletPanel_Email()
        {
            var panel = WalletPanels.Find(walletPanel => walletPanel.Identifier == "EcosystemWallet_Email");

            CloseAllPanels();

            ClearLog(panel.LogText);
            panel.Panel.SetActive(true);

            panel.BackButton.onClick.RemoveAllListeners();
            panel.BackButton.onClick.AddListener(InitializeEcosystemWalletPanel);

            panel.InputFieldSubmitButton.onClick.RemoveAllListeners();
            panel.InputFieldSubmitButton.onClick.AddListener(() =>
            {
                try
                {
                    var email = panel.InputField.text;
                    var ecosystemWalletOptions = new EcosystemWalletOptions(ecosystemId: "ecosystem.the-bonfire", email: email);
                    var options = new WalletOptions(provider: WalletProvider.EcosystemWallet, chainId: ActiveChainId, ecosystemWalletOptions: ecosystemWalletOptions);
                    ConnectWallet(options);
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });
        }

        private void InitializeEcosystemWalletPanel_Phone()
        {
            var panel = WalletPanels.Find(walletPanel => walletPanel.Identifier == "EcosystemWallet_Phone");

            CloseAllPanels();

            ClearLog(panel.LogText);
            panel.Panel.SetActive(true);

            panel.BackButton.onClick.RemoveAllListeners();
            panel.BackButton.onClick.AddListener(InitializeEcosystemWalletPanel);

            panel.InputFieldSubmitButton.onClick.RemoveAllListeners();
            panel.InputFieldSubmitButton.onClick.AddListener(() =>
            {
                try
                {
                    var phone = panel.InputField.text;
                    var ecosystemWalletOptions = new EcosystemWalletOptions(ecosystemId: "ecosystem.the-bonfire", phoneNumber: phone);
                    var options = new WalletOptions(provider: WalletProvider.EcosystemWallet, chainId: ActiveChainId, ecosystemWalletOptions: ecosystemWalletOptions);
                    ConnectWallet(options);
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });
        }

        private void InitializeEcosystemWalletPanel_Socials()
        {
            var panel = WalletPanels.Find(walletPanel => walletPanel.Identifier == "EcosystemWallet_Socials");

            CloseAllPanels();

            ClearLog(panel.LogText);
            panel.Panel.SetActive(true);

            panel.BackButton.onClick.RemoveAllListeners();
            panel.BackButton.onClick.AddListener(InitializeEcosystemWalletPanel);

            // socials action 1 is google, 2 is apple 3 is discord

            panel.Action1Button.onClick.RemoveAllListeners();
            panel.Action1Button.onClick.AddListener(() =>
            {
                try
                {
                    Log(panel.LogText, "Authenticating...");
                    var ecosystemWalletOptions = new EcosystemWalletOptions(ecosystemId: "ecosystem.the-bonfire", authprovider: AuthProvider.Google);
                    var options = new WalletOptions(provider: WalletProvider.EcosystemWallet, chainId: ActiveChainId, ecosystemWalletOptions: ecosystemWalletOptions);
                    ConnectWallet(options);
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });

            panel.Action2Button.onClick.RemoveAllListeners();
            panel.Action2Button.onClick.AddListener(() =>
            {
                try
                {
                    Log(panel.LogText, "Authenticating...");
                    var ecosystemWalletOptions = new EcosystemWalletOptions(ecosystemId: "ecosystem.the-bonfire", authprovider: AuthProvider.Apple);
                    var options = new WalletOptions(provider: WalletProvider.EcosystemWallet, chainId: ActiveChainId, ecosystemWalletOptions: ecosystemWalletOptions);
                    ConnectWallet(options);
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });

            panel.Action3Button.onClick.RemoveAllListeners();
            panel.Action3Button.onClick.AddListener(() =>
            {
                try
                {
                    Log(panel.LogText, "Authenticating...");
                    var ecosystemWalletOptions = new EcosystemWalletOptions(ecosystemId: "ecosystem.the-bonfire", authprovider: AuthProvider.Discord);
                    var options = new WalletOptions(provider: WalletProvider.EcosystemWallet, chainId: ActiveChainId, ecosystemWalletOptions: ecosystemWalletOptions);
                    ConnectWallet(options);
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });
        }

        private void InitializeContractsPanel()
        {
            var panel = WalletPanels.Find(walletPanel => walletPanel.Identifier == "Contracts");

            CloseAllPanels();

            ClearLog(panel.LogText);
            panel.Panel.SetActive(true);

            panel.BackButton.onClick.RemoveAllListeners();
            panel.BackButton.onClick.AddListener(InitializePanels);

            panel.NextButton.onClick.RemoveAllListeners();
            panel.NextButton.onClick.AddListener(InitializeAccountAbstractionPanel);

            // Get NFT
            panel.Action1Button.onClick.RemoveAllListeners();
            panel.Action1Button.onClick.AddListener(async () =>
            {
                try
                {
                    LoadingLog(panel.LogText);
                    var dropErc1155Contract = await ThirdwebManager.Instance.GetContract(address: "0x94894F65d93eb124839C667Fc04F97723e5C4544", chainId: ActiveChainId);
                    var nft = await dropErc1155Contract.ERC1155_GetNFT(tokenId: 1);
                    Log(panel.LogText, $"NFT: {JsonConvert.SerializeObject(nft.Metadata)}");
                    var sprite = await nft.GetNFTSprite(client: ThirdwebManager.Instance.Client);
                    // spawn image for 3s
                    var image = new GameObject("NFT Image", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    image.transform.SetParent(panel.Panel.transform, false);
                    image.GetComponent<Image>().sprite = sprite;
                    Destroy(image, 3f);
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });

            // Call contract
            panel.Action2Button.onClick.RemoveAllListeners();
            panel.Action2Button.onClick.AddListener(async () =>
            {
                try
                {
                    LoadingLog(panel.LogText);
                    var contract = await ThirdwebManager.Instance.GetContract(address: "0x6A7a26c9a595E6893C255C9dF0b593e77518e0c3", chainId: ActiveChainId);
                    var result = await contract.ERC1155_URI(tokenId: 1);
                    Log(panel.LogText, $"Result (uri): {result}");
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });

            // Get ERC20 Balance
            panel.Action3Button.onClick.RemoveAllListeners();
            panel.Action3Button.onClick.AddListener(async () =>
            {
                try
                {
                    LoadingLog(panel.LogText);
                    var dropErc20Contract = await ThirdwebManager.Instance.GetContract(address: "0xEBB8a39D865465F289fa349A67B3391d8f910da9", chainId: ActiveChainId);
                    var symbol = await dropErc20Contract.ERC20_Symbol();
                    var balance = await dropErc20Contract.ERC20_BalanceOf(ownerAddress: await ThirdwebManager.Instance.GetActiveWallet().GetAddress());
                    var balanceEth = Utils.ToEth(wei: balance.ToString(), decimalsToDisplay: 0, addCommas: false);
                    Log(panel.LogText, $"Balance: {balanceEth} {symbol}");
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });
        }

        private async void InitializeAccountAbstractionPanel()
        {
            var currentWallet = ThirdwebManager.Instance.GetActiveWallet();
            var smartWallet = await ThirdwebManager.Instance.UpgradeToSmartWallet(personalWallet: currentWallet, chainId: ActiveChainId, smartWalletOptions: new SmartWalletOptions(sponsorGas: true));

            var panel = WalletPanels.Find(walletPanel => walletPanel.Identifier == "AccountAbstraction");

            CloseAllPanels();

            ClearLog(panel.LogText);
            panel.Panel.SetActive(true);

            panel.BackButton.onClick.RemoveAllListeners();
            panel.BackButton.onClick.AddListener(InitializePanels);

            // Personal Sign (1271)
            panel.Action1Button.onClick.RemoveAllListeners();
            panel.Action1Button.onClick.AddListener(async () =>
            {
                try
                {
                    var message = "Hello, World!";
                    var signature = await smartWallet.PersonalSign(message);
                    Log(panel.LogText, $"Signature: {signature}");
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });

            // Create Session Key
            panel.Action2Button.onClick.RemoveAllListeners();
            panel.Action2Button.onClick.AddListener(async () =>
            {
                try
                {
                    Log(panel.LogText, "Granting Session Key...");
                    var randomWallet = await PrivateKeyWallet.Generate(ThirdwebManager.Instance.Client);
                    var randomWalletAddress = await randomWallet.GetAddress();
                    var timeTomorrow = Utils.GetUnixTimeStampNow() + 60 * 60 * 24;
                    var sessionKey = await smartWallet.CreateSessionKey(
                        signerAddress: randomWalletAddress,
                        approvedTargets: new List<string> { Constants.ADDRESS_ZERO },
                        nativeTokenLimitPerTransactionInWei: "0",
                        permissionStartTimestamp: "0",
                        permissionEndTimestamp: timeTomorrow.ToString(),
                        reqValidityStartTimestamp: "0",
                        reqValidityEndTimestamp: timeTomorrow.ToString()
                    );
                    Log(panel.LogText, $"Session Key Created for {randomWalletAddress}: {sessionKey.TransactionHash}");
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });

            // Get Active Signers
            panel.Action3Button.onClick.RemoveAllListeners();
            panel.Action3Button.onClick.AddListener(async () =>
            {
                try
                {
                    LoadingLog(panel.LogText);
                    var activeSigners = await smartWallet.GetAllActiveSigners();
                    Log(panel.LogText, $"Active Signers: {JsonConvert.SerializeObject(activeSigners)}");
                }
                catch (System.Exception e)
                {
                    Log(panel.LogText, e.Message);
                }
            });
        }

        private void CloseAllPanels()
        {
            ConnectWalletPanel.SetActive(false);
            foreach (var walletPanel in WalletPanels)
            {
                walletPanel.Panel.SetActive(false);
            }
        }

        private void ClearLog(TMP_Text logText)
        {
            logText.text = string.Empty;
        }

        private void Log(TMP_Text logText, string message)
        {
            logText.text = message;
            ThirdwebDebug.Log(message);
        }

        private void LoadingLog(TMP_Text logText)
        {
            logText.text = "Loading...";
        }
    }
}
#3#



/*
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Thirdweb.Unity.Examples
{
    public class WalletConnectDebugManager : MonoBehaviour
    {
        [field: SerializeField, Header("Wallet Options")]
        private ulong ActiveChainId = 421614;

        [field: SerializeField]
        private bool WebglForceMetamaskExtension = false;

        [field: SerializeField, Header("Connect")]
        private Button WalletConnectButton;
        [field: SerializeField, Header("Address")]
        private TextMeshProUGUI WalletAddress;
        [field: SerializeField, Header("Balance")]
        private TextMeshProUGUI WalletBalance;
        [field: SerializeField, Header("Balance")]
        private TextMeshProUGUI DebugText;
        
        
        private ThirdwebChainData _chainDetails;

        private void Awake()
        {
            Initialize();
        }

        private async void Start()
        {
            // Try to fetch chain metadata (optional, used for currency symbol)
            try
            {
                _chainDetails = await Utils.GetChainMetadata(client: ThirdwebManager.Instance.Client, chainId: ActiveChainId);
                Debug.Log($"Chain metadata loaded: {_chainDetails?.NativeCurrency?.Symbol ?? "UNKNOWN"}");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Failed to fetch chain metadata: {e.Message}. Falling back to ETH.");
                _chainDetails = new ThirdwebChainData()
                {
                    NativeCurrency = new ThirdwebChainNativeCurrency()
                    {
                        Decimals = 18,
                        Name = "ETH",
                        Symbol = "ETH"
                    }
                };
            }
        }

        private void Initialize()
        {
            // Only bind wallet connect button — everything else is removed (no UI)
            if (WalletConnectButton != null)
            {
                WalletConnectButton.onClick.RemoveAllListeners();
                WalletConnectButton.onClick.AddListener(() =>
                {
                    var options = GetWalletOptions(WalletProvider.WalletConnectWallet);
                    ConnectWallet(options);
                });
            }
            else
            {
                Debug.LogWarning("WalletConnectButton not assigned. You can call ConnectWallet(GetWalletOptions(...)) manually.");
            }
        }

        /// <summary>
        /// Connects wallet and logs debug information (address, signature sample, balance).
        /// No UI is used — all output goes to Debug.Log.
        /// </summary>
        private async void ConnectWallet(WalletOptions options)
        {
            Debug.Log("Connecting wallet...");
            IThirdwebWallet wallet;
            try
            { 
                 wallet = await ThirdwebManager.Instance.ConnectWallet(options);
                //wallet = await ThirdwebManager.Instance.ConnectWallet(options);
                if (wallet == null)
                {
                    Debug.LogError("ConnectWallet returned null wallet.");
                    DebugText.SetText("ConnectWallet returned null wallet.");
                    return;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to connect wallet: {e.Message}");
                DebugText.SetText($"Failed to connect wallet: {e.Message}");
                return;
            }

            // Address
            try
            {
                var address = await wallet.GetAddress();
                Debug.Log($"Connected address: {address}");
                WalletAddress.SetText(address);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to get address: {e.Message}");
                DebugText.SetText($"Failed to get address: {e.Message}");

            }

            // Personal sign (example)
            try
            {
                var message = "Foxy MVP Test";
                var signature = await wallet.PersonalSign(message);
                Debug.Log($"Signature (personalSign) for message '{message}': {signature}");
                DebugText.SetText($"Signature (personalSign) for message '{message}': {signature}");
                
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to personal sign: {e.Message}");
                DebugText.SetText($"Failed to personal sign: {e.Message}");

            }

            // Balance
            try
            {
                var balance = await wallet.GetBalance(chainId: ActiveChainId);
                var balanceEth = Utils.ToEth(wei: balance.ToString(), decimalsToDisplay: 4, addCommas: true);
                var symbol = _chainDetails?.NativeCurrency?.Symbol ?? "ETH";
                Debug.Log($"Balance: {balanceEth} {symbol} (raw wei: {balance})");
                WalletBalance.SetText(balanceEth+symbol);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to get balance: {e.Message}");
                DebugText.SetText($"Failed to get balance: {e.Message}");

            }

            Debug.Log("WalletConnect flow finished (debug only).");
                DebugText.SetText("WalletConnect flow finished (debug only).");
            
        }

        private WalletOptions GetWalletOptions(WalletProvider provider)
        {
            // Keep the WebGL + force metamask behavior from the original sample
            if (provider == WalletProvider.WalletConnectWallet)
            {
                var externalWalletProvider =
                    Application.platform == RuntimePlatform.WebGLPlayer && WebglForceMetamaskExtension
                        ? WalletProvider.MetaMaskWallet
                        : WalletProvider.WalletConnectWallet;
                return new WalletOptions(provider: externalWalletProvider, chainId: ActiveChainId);
            }

            throw new System.NotImplementedException("This debug manager only provides WalletConnect options.");
        }
    }
}
#3#






/*
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Thirdweb.Unity; // ensure this matches your Thirdweb SDK namespace

namespace Thirdweb.Unity.Examples
{
    public class WalletConnector : MonoBehaviour
    {
        [Header("General")]
        [Tooltip("If true AND running as WebGL, attempt MetaMask browser extension. Otherwise use WalletConnect (recommended for mobile).")]
        [SerializeField] private bool UseWebGLMetaMask = true;

        [Header("Chain / Wallet")]
        [Tooltip("Active chain id to use for balance/signing (e.g., 1 ETH mainnet, 421614 ARB Goerli, etc).")]
        [SerializeField] private ulong ActiveChainId = 421614;

        [Header("UI (optional)")]
        [SerializeField] private Button WalletConnectButton;
        [SerializeField] private TextMeshProUGUI WalletAddress;
        [SerializeField] private TextMeshProUGUI WalletBalance;
        [SerializeField] private TextMeshProUGUI DebugText;

        private ThirdwebChainData _chainDetails;

        private void Awake()
        {
            BindUi();
        }

        private async void Start()
        {
            // Fetch chain metadata (optional) to display symbol for balances
            try
            {
                _chainDetails = await Utils.GetChainMetadata(client: ThirdwebManager.Instance.Client, chainId: ActiveChainId);
                Debug.Log($"Chain metadata loaded: {_chainDetails?.NativeCurrency?.Symbol ?? "UNKNOWN"}");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Failed to fetch chain metadata: {e.Message}. Falling back to ETH.");
                _chainDetails = new ThirdwebChainData()
                {
                    NativeCurrency = new ThirdwebChainNativeCurrency()
                    {
                        Decimals = 18,
                        Name = "ETH",
                        Symbol = "ETH"
                    }
                };
            }
        }

        private void BindUi()
        {
            if (WalletConnectButton == null) return;

            WalletConnectButton.onClick.RemoveAllListeners();
            WalletConnectButton.onClick.AddListener(OnConnectClicked);
        }

        private void OnConnectClicked()
        {
            // Determine provider choice based on platform and inspector bool
            WalletProvider requestedProvider = WalletProvider.WalletConnectWallet; // default
            if (Application.platform == RuntimePlatform.WebGLPlayer && UseWebGLMetaMask)
            {
                // On WebGL and user enabled the bool, use MetaMask extension
                requestedProvider = WalletProvider.MetaMaskWallet;
                LogDebug("Platform=WebGL, UseWebGLMetaMask=true -> using MetaMask extension (WebGL).");
            }
            else
            {
                // On native Android/iOS (or WebGL when bool=false) use WalletConnect
                requestedProvider = WalletProvider.WalletConnectWallet;
                LogDebug("Using WalletConnect (native mobile or WebGL MetaMask disabled).");
            }

            var options = GetWalletOptions(requestedProvider);
            ConnectWallet(options);
        }

        private async void ConnectWallet(WalletOptions options)
        {
            LogDebug("Connecting wallet...");
            IThirdwebWallet wallet = null;

            try
            {
                // ThirdwebManager.Instance.ConnectWallet will show the appropriate flow for the provider
                wallet = await ThirdwebManager.Instance.ConnectWallet(options);
                if (wallet == null)
                {
                    LogError("ConnectWallet returned null wallet.");
                    return;
                }
            }
            catch (System.Exception e)
            {
                LogError($"Failed to connect wallet: {e.Message}");
                return;
            }

            // Get address
            try
            {
                var address = await wallet.GetAddress();
                LogDebug($"Connected address: {address}");
                WalletAddress?.SetText(address);
            }
            catch (System.Exception e)
            {
                LogError($"Failed to get address: {e.Message}");
            }

            // Example: personalSign
            try
            {
                var message = "Foxy MVP Test";
                var signature = await wallet.PersonalSign(message);
                LogDebug($"Signature (personalSign) for '{message}': {signature}");
            }
            catch (System.Exception e)
            {
                LogError($"Failed to personal sign: {e.Message}");
            }

            // Get balance
            try
            {
                var balance = await wallet.GetBalance(chainId: ActiveChainId);
                var balanceEth = Utils.ToEth(wei: balance.ToString(), decimalsToDisplay: 4, addCommas: true);
                var symbol = _chainDetails?.NativeCurrency?.Symbol ?? "ETH";
                LogDebug($"Balance: {balanceEth} {symbol} (raw wei: {balance})");
                WalletBalance?.SetText($"{balanceEth} {symbol}");
            }
            catch (System.Exception e)
            {
                LogError($"Failed to get balance: {e.Message}");
            }

            LogDebug("Wallet flow finished.");
        }

        private WalletOptions GetWalletOptions(WalletProvider provider)
        {
            // Decide external wallet provider to hand to Thirdweb.
            // For WalletConnect provider we still set provider to WalletConnectWallet.
            // For WebGL MetaMask extension we set provider to MetaMaskWallet.
            if (provider == WalletProvider.WalletConnectWallet || provider == WalletProvider.MetaMaskWallet)
            {
                // On WebGL, if MetaMask is selected, we keep it; otherwise WalletConnect is used.
                // Thirdweb's WalletOptions presently accepts provider and chainId; adjust if your SDK version needs extra fields.
                return new WalletOptions(provider: provider, chainId: ActiveChainId);
            }

            // Fallback: force WalletConnect
            return new WalletOptions(provider: WalletProvider.WalletConnectWallet, chainId: ActiveChainId);
        }

        #region Logging helpers
        private void LogDebug(string msg)
        {
            Debug.Log(msg);
            if (DebugText != null)
            {
                DebugText.SetText(msg);
            }
        }

        private void LogError(string msg)
        {
            Debug.LogError(msg);
            if (DebugText != null)
            {
                DebugText.SetText(msg);
            }
        }
        #endregion
    }
}
#3#






/*
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Thirdweb.Unity;

namespace Thirdweb.Unity
{
    public class WalletConnector : MonoBehaviour
    {
        [Header("General")]
        [Tooltip("If true AND running as WebGL, attempt MetaMask browser extension. Otherwise use WalletConnect (recommended for mobile).")]
        [SerializeField] private bool UseWebGLMetaMask = true;

        [Header("Chain / Wallet")]
        [Tooltip("Active chain id to use for balance/signing (e.g., 1 ETH mainnet, 421614 ARB Sepolia, etc).")]
        [SerializeField] private ulong ActiveChainId = 1;

        [Header("Deep Link Configuration - FoxyMVP")]
        [Tooltip("Your app's deep link scheme (must match AndroidManifest.xml)")]
        [SerializeField] private string AppScheme = "com.foxymvp";

        [Header("UI (optional)")]
        [SerializeField] private Button WalletConnectButton;
        [SerializeField] private Button DisconnectButton;
        [SerializeField] private TextMeshProUGUI WalletAddress;
        [SerializeField] private TextMeshProUGUI WalletBalance;
        [SerializeField] private TextMeshProUGUI DebugText;
        [SerializeField] private GameObject ConnectedPanel;
        [SerializeField] private GameObject DisconnectedPanel;

        private ThirdwebChainData _chainDetails;
        private IThirdwebWallet _connectedWallet;
        private bool _isConnecting = false;

        private void Awake()
        {
            BindUi();
            
            // CRITICAL: Set up deep link handling for Android/iOS
            Application.deepLinkActivated += OnDeepLinkActivated;
            
            LogDebug("WalletConnector initialized for FoxyMVP");
        }

        private void OnDestroy()
        {
            Application.deepLinkActivated -= OnDeepLinkActivated;
        }

        private async void Start()
        {
            // Check if app was opened via deep link
            if (!string.IsNullOrEmpty(Application.absoluteURL))
            {
                LogDebug($"App opened with deep link: {Application.absoluteURL}");
                OnDeepLinkActivated(Application.absoluteURL);
            }

            UpdateUI(false);

            // Fetch chain metadata
            try
            {
                _chainDetails = await Utils.GetChainMetadata(
                    client: ThirdwebManager.Instance.Client, 
                    chainId: ActiveChainId
                );
                LogDebug($"Chain metadata loaded: {_chainDetails?.NativeCurrency?.Symbol ?? "UNKNOWN"}");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Failed to fetch chain metadata: {e.Message}");
                _chainDetails = new ThirdwebChainData()
                {
                    NativeCurrency = new ThirdwebChainNativeCurrency()
                    {
                        Decimals = 18,
                        Name = "ETH",
                        Symbol = "ETH"
                    }
                };
            }
        }

        private void OnDeepLinkActivated(string url)
        {
            LogDebug($"[DEEPLINK] Received: {url}");
            
            // This is called when MetaMask redirects back to your app
            // Thirdweb SDK handles this automatically, but we log for debugging
            if (url.Contains("wc?") || url.Contains("walletconnect"))
            {
                LogDebug("[DEEPLINK] WalletConnect callback detected - connection should complete");
            }
            else if (url.Contains("ethereum"))
            {
                LogDebug("[DEEPLINK] Ethereum scheme detected");
            }
        }

        private void BindUi()
        {
            if (WalletConnectButton != null)
            {
                WalletConnectButton.onClick.RemoveAllListeners();
                WalletConnectButton.onClick.AddListener(OnConnectClicked);
            }

            if (DisconnectButton != null)
            {
                DisconnectButton.onClick.RemoveAllListeners();
                DisconnectButton.onClick.AddListener(OnDisconnectClicked);
            }
        }

        private void OnConnectClicked()
        {
            if (_isConnecting)
            {
                LogDebug("Connection already in progress... Please wait.");
                return;
            }

            // Check if already connected
            if (_connectedWallet != null)
            {
                LogDebug("Wallet already connected!");
                return;
            }

            // Determine provider based on platform
            WalletProvider requestedProvider;
            
            #if UNITY_WEBGL && !UNITY_EDITOR
            if (UseWebGLMetaMask)
            {
                requestedProvider = WalletProvider.MetaMaskWallet;
                LogDebug("[PLATFORM] WebGL detected → Using MetaMask Browser Extension");
            }
            else
            {
                requestedProvider = WalletProvider.WalletConnectWallet;
                LogDebug("[PLATFORM] WebGL detected → Using WalletConnect");
            }
            #elif UNITY_ANDROID || UNITY_IOS
            // CRITICAL: On mobile, ALWAYS use WalletConnect
            requestedProvider = WalletProvider.WalletConnectWallet;
            LogDebug($"[PLATFORM] Mobile detected ({Application.platform}) → Using WalletConnect");
            LogDebug($"[DEEPLINK] Expecting callback to: {AppScheme}://walletconnect");
            #else
            requestedProvider = WalletProvider.WalletConnectWallet;
            LogDebug($"[PLATFORM] {Application.platform} → Using WalletConnect");
            #endif

            var options = GetWalletOptions(requestedProvider);
            ConnectWallet(options);
        }

        private void OnDisconnectClicked()
        {
            DisconnectWallet();
        }

        private async void ConnectWallet(WalletOptions options)
        {
            _isConnecting = true;
            LogDebug("⏳ Connecting wallet...");
            LogDebug($"📱 Chain ID: {ActiveChainId}");
            LogDebug($"🔗 Deep Link Scheme: {AppScheme}://walletconnect");

            try
            {
                // Connect wallet - this will open MetaMask app on Android
                _connectedWallet = await ThirdwebManager.Instance.ConnectWallet(options);
                
                if (_connectedWallet == null)
                {
                    LogError("❌ ConnectWallet returned null wallet.");
                    _isConnecting = false;
                    return;
                }

                LogDebug("✅ Wallet connected successfully!");

                // Get and display wallet info
                await UpdateWalletInfo();
                
                UpdateUI(true);
            }
            catch (System.Exception e)
            {
                LogError($"❌ Failed to connect wallet: {e.Message}");
                Debug.LogError($"Stack trace: {e.StackTrace}");
            }
            finally
            {
                _isConnecting = false;
            }
        }

        private async System.Threading.Tasks.Task UpdateWalletInfo()
        {
            if (_connectedWallet == null) return;

            // Get address
            try
            {
                var address = await _connectedWallet.GetAddress();
                LogDebug($"📍 Address: {address}");
                
                string shortAddress = $"{address.Substring(0, 6)}...{address.Substring(address.Length - 4)}";
                WalletAddress?.SetText(shortAddress);
            }
            catch (System.Exception e)
            {
                LogError($"Failed to get address: {e.Message}");
            }

            // Example: personalSign
            try
            {
                var message = "Welcome to FoxyMVP! Sign to authenticate.";
                var signature = await _connectedWallet.PersonalSign(message);
                LogDebug($"✍️ Signature: {signature.Substring(0, 10)}...");
            }
            catch (System.Exception e)
            {
                LogError($"Failed to personal sign: {e.Message}");
            }

            // Get balance
            try
            {
                var balance = await _connectedWallet.GetBalance(chainId: ActiveChainId);
                var balanceEth = Utils.ToEth(
                    wei: balance.ToString(), 
                    decimalsToDisplay: 4, 
                    addCommas: true
                );
                var symbol = _chainDetails?.NativeCurrency?.Symbol ?? "ETH";
                LogDebug($"💰 Balance: {balanceEth} {symbol}");
                WalletBalance?.SetText($"{balanceEth} {symbol}");
            }
            catch (System.Exception e)
            {
                LogError($"Failed to get balance: {e.Message}");
            }
        }

        private async void DisconnectWallet()
        {
            if (_connectedWallet != null)
            {
                try
                {
                    // Correct way to disconnect in Thirdweb Unity SDK
                    await _connectedWallet.Disconnect();
                    _connectedWallet = null;
                    
                    WalletAddress?.SetText("Not Connected");
                    WalletBalance?.SetText("0.00");
                    
                    UpdateUI(false);
                    
                    LogDebug("🔌 Wallet disconnected.");
                }
                catch (System.Exception e)
                {
                    LogError($"Error disconnecting: {e.Message}");
                    
                    // Force cleanup even if disconnect fails
                    _connectedWallet = null;
                    UpdateUI(false);
                }
            }
            else
            {
                LogDebug("No wallet connected to disconnect.");
            }
        }

        private WalletOptions GetWalletOptions(WalletProvider provider)
        {
            // Configure wallet options with proper settings for FoxyMVP
            var options = new WalletOptions(
                provider: provider, 
                chainId: ActiveChainId
            );

            LogDebug($"[OPTIONS] Provider: {provider}, ChainId: {ActiveChainId}");

            return options;
        }

        private void UpdateUI(bool isConnected)
        {
            if (ConnectedPanel != null)
                ConnectedPanel.SetActive(isConnected);
            
            if (DisconnectedPanel != null)
                DisconnectedPanel.SetActive(!isConnected);

            if (WalletConnectButton != null)
                WalletConnectButton.interactable = !isConnected && !_isConnecting;

            if (DisconnectButton != null)
                DisconnectButton.gameObject.SetActive(isConnected);
        }

        #region Logging helpers
        private void LogDebug(string msg)
        {
            Debug.Log($"[FoxyMVP] {msg}");
            if (DebugText != null)
            {
                DebugText.SetText(msg);
            }
        }

        private void LogError(string msg)
        {
            Debug.LogError($"[FoxyMVP] {msg}");
            if (DebugText != null)
            {
                DebugText.SetText($"❌ ERROR: {msg}");
            }
        }
        #endregion

        #region Android MetaMask Detection (Optional but helpful)
        private bool IsMetaMaskInstalled()
        {
            #if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                AndroidJavaObject packageManager = currentActivity.Call<AndroidJavaObject>("getPackageManager");
                
                // Try to get MetaMask package info
                packageManager.Call<AndroidJavaObject>("getPackageInfo", "io.metamask", 0);
                return true;
            }
            catch
            {
                return false;
            }
            #else
            return true; // Assume installed on other platforms
            #endif
        }

        // Call this before connecting if you want to check
        private void CheckMetaMaskInstallation()
        {
            if (!IsMetaMaskInstalled())
            {
                LogError("⚠️ MetaMask not installed. Please install MetaMask app first.");
                // Optionally open Play Store
                // Application.OpenURL("market://details?id=io.metamask");
            }
            else
            {
                LogDebug("✅ MetaMask detected on device");
            }
        }
        #endregion
    }
}
#3#


using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Thirdweb.Unity;

// Put this class in your project as Assets/Scripts/WalletConnector.cs
namespace Thirdweb.Unity
{
    public class WalletConnector : MonoBehaviour
    {
        [Header("General")]
        [Tooltip("If true AND running as WebGL, attempt MetaMask browser extension. Otherwise use WalletConnect (recommended for mobile).")]
        [SerializeField] private bool UseWebGLMetaMask = true;

        [Header("Chain / Wallet")]
        [Tooltip("Active chain id to use for balance/signing (e.g., 1 ETH mainnet, 421613 ARB Sepolia, etc).")]
        [SerializeField] private ulong ActiveChainId = 1;

        [Header("Deep Link Configuration - FoxyMVP")]
        [Tooltip("Your app's deep link scheme (must match AndroidManifest.xml). Example: com.foxymvp")]
        [SerializeField] private string AppScheme = "com.foxymvp";

        [Header("UI (optional)")]
        [SerializeField] private Button WalletConnectButton;
        [SerializeField] private Button DisconnectButton;
        [SerializeField] private TextMeshProUGUI WalletAddress;
        [SerializeField] private TextMeshProUGUI WalletBalance;
        [SerializeField] private TextMeshProUGUI DebugText;
        [SerializeField] private GameObject ConnectedPanel;
        [SerializeField] private GameObject DisconnectedPanel;

        private ThirdwebChainData _chainDetails;
        private IThirdwebWallet _connectedWallet;
        private bool _isConnecting = false;

        private void Awake()
        {
            BindUi();

            // Subscribe to deep link events (when Unity receives them)
            Application.deepLinkActivated += OnDeepLinkActivated;

            LogDebug("WalletConnector initialized for FoxyMVP");

            // Immediately attempt to read any initial deep link (important for cold start)
            GetInitialDeepLink();
        }

        private void OnDestroy()
        {
            Application.deepLinkActivated -= OnDeepLinkActivated;
        }

        private async void Start()
        {
            UpdateUI(false);

            // Fetch chain metadata (graceful fallback if network fails)
            try
            {
                _chainDetails = await Utils.GetChainMetadata(
                    client: ThirdwebManager.Instance.Client,
                    chainId: ActiveChainId
                );
                LogDebug($"Chain metadata loaded: {_chainDetails?.NativeCurrency?.Symbol ?? "UNKNOWN"}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Failed to fetch chain metadata: {e.Message}");
                _chainDetails = new ThirdwebChainData()
                {
                    NativeCurrency = new ThirdwebChainNativeCurrency()
                    {
                        Decimals = 18,
                        Name = "ETH",
                        Symbol = "ETH"
                    }
                };
            }
        }

        #region Deep link handling

        // Called by Unity when a deep link arrives in the normal flow
        private void OnDeepLinkActivated(string url)
        {
            LogDebug($"[DEEPLINK] Received (deepLinkActivated): {url}");
            ProcessDeepLink(url);
        }

        // Process deep link URI string here (WalletConnect URIs will be like com.foxymvp://walletconnect?uri=wc%3A...)
        private void ProcessDeepLink(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                LogDebug("[DEEPLINK] Empty url.");
                return;
            }

            // Always log for debugging. If using WalletConnect, SDK should pick up the incoming URI automatically.
            LogDebug($"[DEEPLINK] Processing URL: {url}");

            // Heuristics to detect wallet connect callback
            if (url.Contains("wc?") || url.Contains("walletconnect") || url.Contains("wc%3A") || url.Contains("wc:"))
            {
                LogDebug("[DEEPLINK] WalletConnect callback detected - connection should complete");
            }
            else if (url.StartsWith("ethereum:"))
            {
                LogDebug("[DEEPLINK] Ethereum scheme detected");
            }
            else
            {
                LogDebug("[DEEPLINK] Unknown scheme/host; forwarding to SDK if applicable.");
            }

            // Thirdweb SDK listens to Application.deepLinkActivated / Android intent internally.
            // No direct call needed here — but you can optionally pass the URL to the SDK if it exposes such API.
        }

        // Read initial Android intent data for cold-start deep links
        private void GetInitialDeepLink()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (currentActivity == null)
                    {
                        LogDebug("[DEEPLINK] currentActivity is null");
                        return;
                    }

                    AndroidJavaObject intent = currentActivity.Call<AndroidJavaObject>("getIntent");
                    if (intent == null)
                    {
                        LogDebug("[DEEPLINK] initial intent is null");
                        return;
                    }

                    AndroidJavaObject data = intent.Call<AndroidJavaObject>("getData"); // android.net.Uri
                    if (data == null)
                    {
                        LogDebug("[DEEPLINK] initial intent data (uri) is null");
                        return;
                    }

                    string uriString = data.Call<string>("toString");
                    if (!string.IsNullOrEmpty(uriString))
                    {
                        LogDebug($"[DEEPLINK][initial] Intent data: {uriString}");
                        ProcessDeepLink(uriString);
                    }
                    else
                    {
                        LogDebug("[DEEPLINK] initial intent contained empty URI string");
                    }
                }
            }
            catch (Exception ex)
            {
                LogDebug($"[DEEPLINK] Error reading initial intent: {ex.Message}");
            }
#else
            if (!string.IsNullOrEmpty(Application.absoluteURL))
            {
                LogDebug($"[DEEPLINK][initial] absoluteURL: {Application.absoluteURL}");
                ProcessDeepLink(Application.absoluteURL);
            }
#endif
        }

        // Called when the app regains focus (useful when returning from MetaMask)
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) return;

            LogDebug("[APP] OnApplicationFocus(true) - re-checking intent for deep link");

#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    AndroidJavaObject intent = currentActivity.Call<AndroidJavaObject>("getIntent");
                    if (intent != null)
                    {
                        AndroidJavaObject data = intent.Call<AndroidJavaObject>("getData");
                        if (data != null)
                        {
                            string uriString = data.Call<string>("toString");
                            if (!string.IsNullOrEmpty(uriString))
                            {
                                LogDebug($"[DEEPLINK][focus] Intent data: {uriString}");
                                ProcessDeepLink(uriString);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogDebug($"[DEEPLINK] Error reading intent on focus: {ex.Message}");
            }
#else
            if (!string.IsNullOrEmpty(Application.absoluteURL))
            {
                LogDebug($"[DEEPLINK][focus] absoluteURL: {Application.absoluteURL}");
                ProcessDeepLink(Application.absoluteURL);
            }
#endif
        }

        #endregion

        #region UI binding & connect/disconnect

        private void BindUi()
        {
            if (WalletConnectButton != null)
            {
                WalletConnectButton.onClick.RemoveAllListeners();
                WalletConnectButton.onClick.AddListener(OnConnectClicked);
            }

            if (DisconnectButton != null)
            {
                DisconnectButton.onClick.RemoveAllListeners();
                DisconnectButton.onClick.AddListener(OnDisconnectClicked);
            }
        }

        private void OnConnectClicked()
        {
            if (_isConnecting)
            {
                LogDebug("Connection already in progress... Please wait.");
                return;
            }

            if (_connectedWallet != null)
            {
                LogDebug("Wallet already connected!");
                return;
            }

            WalletProvider requestedProvider;

#if UNITY_WEBGL && !UNITY_EDITOR
            if (UseWebGLMetaMask)
            {
                requestedProvider = WalletProvider.MetaMaskWallet;
                LogDebug("[PLATFORM] WebGL detected → Using MetaMask Browser Extension");
            }
            else
            {
                requestedProvider = WalletProvider.WalletConnectWallet;
                LogDebug("[PLATFORM] WebGL detected → Using WalletConnect");
            }
#elif UNITY_ANDROID || UNITY_IOS
            // On mobile ALWAYS use WalletConnect (recommended by Thirdweb for mobile).
            requestedProvider = WalletProvider.WalletConnectWallet;
            LogDebug($"[PLATFORM] Mobile detected ({Application.platform}) → Using WalletConnect");
            LogDebug($"[DEEPLINK] Expecting callback to: {AppScheme}://walletconnect");
#else
            requestedProvider = WalletProvider.WalletConnectWallet;
            LogDebug($"[PLATFORM] {Application.platform} → Using WalletConnect");
#endif

            var options = GetWalletOptions(requestedProvider);

            // Optional: log the options (helps debug incorrect scheme setup)
            LogDebug($"[CONNECT] Provider: {requestedProvider}, Chain: {ActiveChainId}, AppScheme: {AppScheme}");

            ConnectWallet(options);
        }

        private void OnDisconnectClicked()
        {
            DisconnectWallet();
        }

        #endregion

        #region Connect / Disconnect implementation

        private async void ConnectWallet(WalletOptions options)
        {
            _isConnecting = true;
            LogDebug("⏳ Connecting wallet...");

            try
            {
                // NOTE: ThirdwebManager.Instance.ConnectWallet will launch WalletConnect mobile flow (open MetaMask/WalletConnect).
                _connectedWallet = await ThirdwebManager.Instance.ConnectWallet(options);

                if (_connectedWallet == null)
                {
                    LogError("❌ ConnectWallet returned null wallet.");
                    _isConnecting = false;
                    return;
                }

                LogDebug("✅ Wallet connected successfully!");
                await UpdateWalletInfo();
                UpdateUI(true);
            }
            catch (Exception e)
            {
                LogError($"❌ Failed to connect wallet: {e.Message}");
                Debug.LogError($"Stack trace: {e.StackTrace}");
            }
            finally
            {
                _isConnecting = false;
            }
        }

        private async void DisconnectWallet()
        {
            if (_connectedWallet != null)
            {
                try
                {
                    await _connectedWallet.Disconnect();
                    _connectedWallet = null;

                    WalletAddress?.SetText("Not Connected");
                    WalletBalance?.SetText("0.00");
                    UpdateUI(false);

                    LogDebug("🔌 Wallet disconnected.");
                }
                catch (Exception e)
                {
                    LogError($"Error disconnecting: {e.Message}");
                    _connectedWallet = null;
                    UpdateUI(false);
                }
            }
            else
            {
                LogDebug("No wallet connected to disconnect.");
            }
        }

        #endregion

        #region Helpers: wallet info + options

        private async System.Threading.Tasks.Task UpdateWalletInfo()
        {
            if (_connectedWallet == null) return;

            try
            {
                var address = await _connectedWallet.GetAddress();
                LogDebug($"📍 Address: {address}");
                string shortAddress = $"{address.Substring(0, 6)}...{address.Substring(address.Length - 4)}";
                WalletAddress?.SetText(shortAddress);
            }
            catch (Exception e)
            {
                LogError($"Failed to get address: {e.Message}");
            }

            try
            {
                var message = "Welcome to FoxyMVP! Sign to authenticate.";
                var signature = await _connectedWallet.PersonalSign(message);
                LogDebug($"✍️ Signature: {signature.Substring(0, Math.Min(10, signature.Length))}...");
            }
            catch (Exception e)
            {
                LogError($"Failed to personal sign: {e.Message}");
            }

            try
            {
                var balance = await _connectedWallet.GetBalance(chainId: ActiveChainId);
                var balanceEth = Utils.ToEth(wei: balance.ToString(), decimalsToDisplay: 4, addCommas: true);
                var symbol = _chainDetails?.NativeCurrency?.Symbol ?? "ETH";
                LogDebug($"💰 Balance: {balanceEth} {symbol}");
                WalletBalance?.SetText($"{balanceEth} {symbol}");
            }
            catch (Exception e)
            {
                LogError($"Failed to get balance: {e.Message}");
            }
        }

        private WalletOptions GetWalletOptions(WalletProvider provider)
        {
            // Default options used by Thirdweb Unity SDK
            var options = new WalletOptions(
                provider: provider,
                chainId: ActiveChainId
            );

            // NOTE: As of the current Thirdweb Unity docs, WalletConnect is the recommended provider for mobile.
            // The SDK manages the WalletConnect URL/redirect automatically. If your SDK version exposes a place to set
            // the deepLink/redirect scheme, set it here. (If you want, tell me your SDK version and I can check exact API).
            //
            // Example (pseudocode / only if the SDK supports it):
            // options.walletConnectRedirect = $"{AppScheme}://walletconnect";
            //
            // For now we log the expected deep link so you can cross-check that MetaMask receives the same URI.
            LogDebug($"[OPTIONS] Provider: {provider}, ChainId: {ActiveChainId}");

            return options;
        }

        #endregion

        #region UI + logging helpers

        private void UpdateUI(bool isConnected)
        {
            if (ConnectedPanel != null)
                ConnectedPanel.SetActive(isConnected);

            if (DisconnectedPanel != null)
                DisconnectedPanel.SetActive(!isConnected);

            if (WalletConnectButton != null)
                WalletConnectButton.interactable = !isConnected && !_isConnecting;

            if (DisconnectButton != null)
                DisconnectButton.gameObject.SetActive(isConnected);
        }

        private void LogDebug(string msg)
        {
            Debug.Log($"[FoxyMVP] {msg}");
            if (DebugText != null)
            {
                DebugText.SetText(msg);
            }
        }

        private void LogError(string msg)
        {
            Debug.LogError($"[FoxyMVP] {msg}");
            if (DebugText != null)
            {
                DebugText.SetText($"❌ ERROR: {msg}");
            }
        }

        #endregion

        #region Optional: MetaMask detection (Android)
        private bool IsMetaMaskInstalled()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                AndroidJavaObject packageManager = currentActivity.Call<AndroidJavaObject>("getPackageManager");
                packageManager.Call<AndroidJavaObject>("getPackageInfo", "io.metamask", 0);
                return true;
            }
            catch
            {
                return false;
            }
#else
            return true;
#endif
        }
        #endregion
    }
}
#2#



using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Thirdweb;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Thirdweb.Unity;

/// <summary>
/// WalletLoginManager
/// - Uses WalletConnect on mobile (Thirdweb Unity SDK).
/// - Expects a single canonical scheme: "com.foxymvp" (must match AndroidManifest.xml).
/// - Waits for deep-link callback or SDK completion with timeout and retry support.
/// - Attempts to set redirect on WalletOptions using reflection (safe if field/property absent).
/// - Provides MetaMask-installed detection and Play Store fallback.
/// </summary>
public class WalletLoginManager : MonoBehaviour
{
    [Header("General")]
    [Tooltip("If true and running WebGL, attempt MetaMask extension. Mobile uses WalletConnect.")]
    [SerializeField] private bool UseWebGLMetaMask = true;

    [Header("Chain / Wallet")]
    [Tooltip("Active chain id to use for balance/signing (1 = Ethereum mainnet).")]
    [SerializeField] private ulong ActiveChainId = 1;

    [Header("Deep Link (canonical scheme)")]
    [Tooltip("Must match the AndroidManifest scheme exactly (case-sensitive).")]
    [SerializeField] private string AppScheme = "com.foxymvp";

    [Header("Timeouts & retries")]
    [Tooltip("Seconds to wait for wallet callback before treating as closed / timed out.")]
    [SerializeField] private int ConnectTimeoutSeconds = 90;

    [Tooltip("Number of automatic retries if connection times out (user will still see UI prompts).")]
    [SerializeField] private int MaxRetries = 1;

    [Header("UI (optional)")]
    [SerializeField] private Button WalletConnectButton;
    [SerializeField] private Button DisconnectButton;
    [SerializeField] private TextMeshProUGUI WalletAddress;
    [SerializeField] private TextMeshProUGUI WalletBalance;
    [SerializeField] private TextMeshProUGUI DebugText;
    [SerializeField] private GameObject ConnectedPanel;
    [SerializeField] private GameObject DisconnectedPanel;
    [SerializeField] private GameObject WaitingForWalletOverlay; // optional overlay telling user to approve in wallet

    // Internal state
    private IThirdwebWallet _connectedWallet;
    private bool _isConnecting = false;
    private TaskCompletionSource<string> _deepLinkTcs;
    private int _retryCount = 0;
    private ThirdwebChainData _chainDetails;

    private void Awake()
    {
        BindUi();
        Application.deepLinkActivated += OnDeepLinkActivated;
        LogDebug($"[INIT] WalletLoginManager Awake. AppScheme='{AppScheme}'");
        GetInitialDeepLink(); // handle cold-start deep links
    }

    private void OnDestroy()
    {
        Application.deepLinkActivated -= OnDeepLinkActivated;
    }

    private async void Start()
    {
        UpdateUI(false);
        try
        {
            _chainDetails = await Utils.GetChainMetadata(ThirdwebManager.Instance.Client, ActiveChainId);
            LogDebug($"[INIT] Chain metadata: {_chainDetails?.NativeCurrency?.Symbol ?? "UNKNOWN"}");
        }
        catch (Exception e)
        {
            LogDebug($"[INIT] Failed to fetch chain metadata: {e.Message}");
        }
    }

    #region UI binding

    private void BindUi()
    {
        if (WalletConnectButton != null)
        {
            WalletConnectButton.onClick.RemoveAllListeners();
            WalletConnectButton.onClick.AddListener(OnConnectButtonClicked);
        }

        if (DisconnectButton != null)
        {
            DisconnectButton.onClick.RemoveAllListeners();
            DisconnectButton.onClick.AddListener(OnDisconnectButtonClicked);
        }

        if (WaitingForWalletOverlay != null)
            WaitingForWalletOverlay.SetActive(false);
    }

    private void UpdateUI(bool isConnected)
    {
        if (ConnectedPanel != null) ConnectedPanel.SetActive(isConnected);
        if (DisconnectedPanel != null) DisconnectedPanel.SetActive(!isConnected);
        if (WalletConnectButton != null) WalletConnectButton.interactable = !_isConnecting && !isConnected;
        if (DisconnectButton != null) DisconnectButton.gameObject.SetActive(isConnected);
    }

    #endregion

    #region Connect/Disconnect entrypoints

    private void OnConnectButtonClicked()
    {
        if (_isConnecting) { LogDebug("[UI] Already connecting..."); return; }
        if (_connectedWallet != null) { LogDebug("[UI] Wallet already connected."); return; }

        // First check if a wallet app (MetaMask) exists. If not, prompt to install.
        if (!IsMetaMaskInstalled())
        {
            // Show user friendly prompt in UI (you can implement custom dialog).
            LogError("[UI] MetaMask not detected on device. Opening Play Store.");
            OpenMetaMaskInStore();
            return;
        }

        // Start connect flow with retries supported
        _retryCount = 0;
        _ = StartConnectFlowWithRetries();
    }

    private void OnDisconnectButtonClicked()
    {
        _ = DisconnectAsync();
    }

    #endregion

    #region Deep-link handling

    private void OnDeepLinkActivated(string url)
    {
        LogDebug($"[DEEPLINK] deepLinkActivated => {url}");
        if (_deepLinkTcs != null && !_deepLinkTcs.Task.IsCompleted)
        {
            _deepLinkTcs.TrySetResult(url);
        }

        // Also process for logging
        ProcessDeepLink(url);
    }

    private void ProcessDeepLink(string url)
    {
        if (string.IsNullOrEmpty(url)) return;
        LogDebug($"[DEEPLINK] Processing: {url}");
        if (url.IndexOf("wc", StringComparison.OrdinalIgnoreCase) >= 0 ||
            url.IndexOf("walletconnect", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            LogDebug("[DEEPLINK] Looks like a WalletConnect redirect.");
        }
    }

    private void GetInitialDeepLink()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                if (activity == null) { LogDebug("[DEEPLINK] currentActivity null"); return; }
                var intent = activity.Call<AndroidJavaObject>("getIntent");
                if (intent == null) { LogDebug("[DEEPLINK] initial intent null"); return; }
                var data = intent.Call<AndroidJavaObject>("getData");
                if (data == null) { LogDebug("[DEEPLINK] initial intent data null"); return; }
                string uri = data.Call<string>("toString");
                if (!string.IsNullOrEmpty(uri))
                {
                    LogDebug($"[DEEPLINK][initial] {uri}");
                    ProcessDeepLink(uri);
                    if (_deepLinkTcs != null && !_deepLinkTcs.Task.IsCompleted) _deepLinkTcs.TrySetResult(uri);
                }
            }
        }
        catch (Exception ex)
        {
            LogDebug($"[DEEPLINK] GetInitialDeepLink error: {ex.Message}");
        }
#else
        if (!string.IsNullOrEmpty(Application.absoluteURL))
        {
            LogDebug($"[DEEPLINK][initial] absoluteURL: {Application.absoluteURL}");
            ProcessDeepLink(Application.absoluteURL);
            if (_deepLinkTcs != null && !_deepLinkTcs.Task.IsCompleted) _deepLinkTcs.TrySetResult(Application.absoluteURL);
        }
#endif
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) return;
        LogDebug("[APP] OnApplicationFocus(true) - re-checking intent");
        GetInitialDeepLink();
    }

    #endregion

    #region Core connect flow (with retries, waiting for deep-link or SDK)

    private async Task StartConnectFlowWithRetries()
    {
        while (_retryCount <= MaxRetries)
        {
            bool success = await TryConnectOnce();
            if (success) return;

            _retryCount++;
            if (_retryCount <= MaxRetries)
            {
                LogDebug($"[RETRY] Attempt {_retryCount} of {MaxRetries}. Retrying connect...");
                // Optionally show a UI pop-up to the user before retrying
                await Task.Delay(800); // short delay before retry
            }
            else
            {
                LogError("[RETRY] Reached max retries. Connect failed.");
                return;
            }
        }
    }

    /// <summary>
    /// Attempts one connect: starts SDK ConnectWallet and waits for either SDK completion or deep-link callback.
    /// Returns true on success (connected), false on failure/timeout.
    /// </summary>
    private async Task<bool> TryConnectOnce()
    {
        _isConnecting = true;
        UpdateUI(false);
        WaitingForWalletOverlaySafe(true);

        try
        {
            WalletProvider provider = GetPlatformProvider();
            WalletOptions options = BuildWalletOptions(provider);

            LogDebug($"[CONNECT] Starting Connect (provider={provider}, chain={ActiveChainId}). Expecting deep link scheme: {AppScheme}");

            // Create TCS to wait for deep link
            _deepLinkTcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

            // Set up timeout cancellation
            using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(ConnectTimeoutSeconds)))
            {
                cts.Token.Register(() =>
                {
                    if (_deepLinkTcs != null && !_deepLinkTcs.Task.IsCompleted)
                        _deepLinkTcs.TrySetCanceled();
                });

                // Start SDK connect (non-blocking)
                Task<IThirdwebWallet> sdkConnectTask = null;
                try
                {
                    sdkConnectTask = ThirdwebManager.Instance.ConnectWallet(options);
                }
                catch (Exception e)
                {
                    LogError($"[CONNECT] SDK ConnectWallet threw exception immediately: {e.Message}");
                    sdkConnectTask = Task.FromResult<IThirdwebWallet>(null);
                }

                // Wait for either SDK task completion or deep-link signal
                var winner = await Task.WhenAny(sdkConnectTask, _deepLinkTcs.Task);

                // If SDK finished first and returned a wallet
                if (winner == sdkConnectTask && sdkConnectTask.IsCompletedSuccessfully && sdkConnectTask.Result != null)
                {
                    _connectedWallet = sdkConnectTask.Result;
                    LogDebug("[CONNECT] SDK returned connected wallet object.");
                    await SafeUpdateWalletInfo();
                    WaitingForWalletOverlaySafe(false);
                    UpdateUI(true);
                    return true;
                }

                // If deep-link received first (or SDK returned null)
                if (_deepLinkTcs.Task.IsCompletedSuccessfully)
                {
                    var deepLinkUrl = _deepLinkTcs.Task.Result;
                    LogDebug($"[CONNECT] Deep-link received: {deepLinkUrl}");

                    // Wait a small time for SDK to complete if it's still pending
                    if (sdkConnectTask != null && !sdkConnectTask.IsCompleted)
                    {
                        LogDebug("[CONNECT] Waiting briefly for SDK to finalize after deep-link...");
                        var completed = await Task.WhenAny(sdkConnectTask, Task.Delay(5000));
                        if (sdkConnectTask.IsCompletedSuccessfully && sdkConnectTask.Result != null)
                        {
                            _connectedWallet = sdkConnectTask.Result;
                            LogDebug("[CONNECT] SDK completed after deep-link and returned wallet.");
                            await SafeUpdateWalletInfo();
                            WaitingForWalletOverlaySafe(false);
                            UpdateUI(true);
                            return true;
                        }
                    }

                    // SDK did not return a wallet object; but deep-link came — sometimes the SDK internally completes the session
                    // Try to fetch wallet state once (non-blocking): attempt to retrieve address from ThirdwebManager if supported (best-effort).
                    // Fallback: treat deep-link as success if SDK or underlying provider acknowledges it — otherwise continue to failure.
                    // For determinism we consider this a partial success signal: prompt user to return to app and check.
                    LogDebug("[CONNECT] Deep-link received but SDK did not return wallet object. This may still be OK if SDK completes asynchronously. Waiting a short additional window...");
                    await Task.Delay(2500);

                    // Try once more to read completion:
                    if (sdkConnectTask != null && sdkConnectTask.IsCompletedSuccessfully && sdkConnectTask.Result != null)
                    {
                        _connectedWallet = sdkConnectTask.Result;
                        LogDebug("[CONNECT] SDK returned wallet on second check.");
                        await SafeUpdateWalletInfo();
                        WaitingForWalletOverlaySafe(false);
                        UpdateUI(true);
                        return true;
                    }

                    // If still no connected wallet, log clear error and return failure.
                    LogError("[CONNECT] Received deep-link but connection did not complete. Possible causes: SDK misconfigured, redirect mismatch, or user closed wallet before approving.");
                    WaitingForWalletOverlaySafe(false);
                    return false;
                }

                // If TCS was canceled (timeout)
                if (_deepLinkTcs.Task.IsCanceled || cts.Token.IsCancellationRequested)
                {
                    LogError($"[CONNECT] Connect timed out after {ConnectTimeoutSeconds} seconds. Wallet app likely closed or no redirect returned.");
                    WaitingForWalletOverlaySafe(false);
                    return false;
                }

                // Fallback: SDK may have failed without deep-link
                if (sdkConnectTask != null && sdkConnectTask.IsCompleted)
                {
                    if (sdkConnectTask.IsFaulted)
                    {
                        LogError($"[CONNECT] SDK Connect task faulted: {sdkConnectTask.Exception?.GetBaseException().Message}");
                    }
                    else
                    {
                        LogError("[CONNECT] SDK Connect completed but did not return a wallet.");
                    }
                }

                WaitingForWalletOverlaySafe(false);
                return false;
            }
        }
        catch (Exception ex)
        {
            LogError($"[CONNECT] Unexpected exception: {ex.Message}");
            WaitingForWalletOverlaySafe(false);
            return false;
        }
        finally
        {
            _isConnecting = false;
            _deepLinkTcs = null;
            UpdateUI(_connectedWallet != null);
        }
    }

    #endregion

    #region Helpers: WalletOptions & Provider

    private WalletProvider GetPlatformProvider()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return UseWebGLMetaMask ? WalletProvider.MetaMaskWallet : WalletProvider.WalletConnectWallet;
#else
        return WalletProvider.WalletConnectWallet;
#endif
    }

    private WalletOptions BuildWalletOptions(WalletProvider provider)
    {
        var options = new WalletOptions(provider: provider, chainId: ActiveChainId);

        // Try to set an explicit redirect/deep-link on WalletOptions via reflection if the SDK supports it.
        string redirect = $"{AppScheme}://walletconnect";
        TrySetRedirectOnOptions(options, redirect);

        LogDebug($"[OPTIONS] provider={provider}, chainId={ActiveChainId}, redirectAttempt={redirect}");
        return options;
    }

    private void TrySetRedirectOnOptions(WalletOptions options, string redirect)
    {
        if (options == null) return;
        Type t = options.GetType();
        string[] candidateNames = new string[] {
            "walletConnectRedirect", "walletConnectDeepLink", "redirectUri", "deepLink", "walletConnectDeepLinkUri", "redirect"
        };

        foreach (var name in candidateNames)
        {
            try
            {
                var pi = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreCase);
                if (pi != null && pi.CanWrite && pi.PropertyType == typeof(string))
                {
                    pi.SetValue(options, redirect);
                    LogDebug($"[REFLECT] Set property '{name}' on WalletOptions to '{redirect}'");
                    return;
                }

                var fi = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreCase);
                if (fi != null && fi.FieldType == typeof(string))
                {
                    fi.SetValue(options, redirect);
                    LogDebug($"[REFLECT] Set field '{name}' on WalletOptions to '{redirect}'");
                    return;
                }
            }
            catch (Exception e)
            {
                LogDebug($"[REFLECT] Failed to set '{name}': {e.Message}");
            }
        }

        LogDebug("[REFLECT] No redirect field/property found on WalletOptions; skipping.");
    }

    #endregion

    #region Wallet info & safe updates

    private async Task SafeUpdateWalletInfo()
    {
        if (_connectedWallet == null) return;
        try
        {
            var address = await _connectedWallet.GetAddress();
            if (!string.IsNullOrEmpty(address))
            {
                WalletAddress?.SetText($"{address.Substring(0, Math.Min(6, address.Length))}...{address.Substring(Math.Max(0, address.Length - 4))}");
                LogDebug($"[WALLET] Address: {address}");
            }
        }
        catch (Exception e)
        {
            LogError("[WALLET] GetAddress error: " + e.Message);
        }

        try
        {
            var balance = await _connectedWallet.GetBalance(chainId: ActiveChainId);
            var balanceEth = Utils.ToEth(balance.ToString(), 4, true);
            WalletBalance?.SetText($"{balanceEth} {_chainDetails?.NativeCurrency?.Symbol ?? "ETH"}");
            LogDebug($"[WALLET] Balance: {balanceEth}");
        }
        catch (Exception e)
        {
            LogError("[WALLET] GetBalance error: " + e.Message);
        }
    }

    private async Task DisconnectAsync()
    {
        if (_connectedWallet == null)
        {
            LogDebug("[DISCONNECT] No wallet connected.");
            return;
        }

        try
        {
            await _connectedWallet.Disconnect();
            LogDebug("[DISCONNECT] Wallet disconnected.");
        }
        catch (Exception e)
        {
            LogError("[DISCONNECT] Error: " + e.Message);
        }
        finally
        {
            _connectedWallet = null;
            WalletAddress?.SetText("Not Connected");
            WalletBalance?.SetText("0.00");
            UpdateUI(false);
        }
    }

    #endregion

    #region MetaMask detection & Play Store

    private bool IsMetaMaskInstalled()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                var pm = activity.Call<AndroidJavaObject>("getPackageManager");
                // metaMask package id may differ by build; check common ones
                string[] candidates = new string[] { "io.metamask", "io.metamask.prod", "io.metamask.dev", "io.metamask.flask" };
                foreach (var pkg in candidates)
                {
                    try
                    {
                        pm.Call<AndroidJavaObject>("getPackageInfo", pkg, 0);
                        LogDebug($"[DETECT] Found wallet package: {pkg}");
                        return true;
                    }
                    catch { /*not found#2# }
                }
            }
            return false;
        }
        catch (Exception ex)
        {
            LogDebug($"[DETECT] Exception checking packages: {ex.Message}");
            return false;
        }
#else
        return true; // assume available in editor/other platforms
#endif
    }

    private void OpenMetaMaskInStore()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var uriClass = new AndroidJavaClass("android.net.Uri"))
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                // Try Play Store intent first
                var intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.VIEW",
                    uriClass.CallStatic<AndroidJavaObject>("parse", "market://details?id=io.metamask"));
                activity.Call("startActivity", intent);
            }
        }
        catch (Exception ex)
        {
            LogDebug($"[STORE] Play Store open failed: {ex.Message}. Opening web URL fallback.");
            Application.OpenURL("https://play.google.com/store/apps/details?id=io.metamask");
        }
#else
        Application.OpenURL("https://play.google.com/store/apps/details?id=io.metamask");
#endif
    }

    #endregion

    #region Small helpers & UI helpers

    private void WaitingForWalletOverlaySafe(bool on)
    {
        try
        {
            if (WaitingForWalletOverlay != null) WaitingForWalletOverlay.SetActive(on);
        }
        catch { }
    }

    private void LogDebug(string msg)
    {
        Debug.Log($"[FoxyMVP] {msg}");
        if (DebugText != null) DebugText.SetText(msg);
    }

    private void LogError(string msg)
    {
        Debug.LogError($"[FoxyMVP] {msg}");
        if (DebugText != null) DebugText.SetText($"❌ {msg}");
    }

    #endregion
}
#1#


// WalletConnectButtonHandler.cs
using System;
using System.Threading.Tasks;
using Thirdweb;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Thirdweb.Unity;

public class WalletConnectButtonHandler : MonoBehaviour
{
    [Header("Connection")]
    [Tooltip("ChainId to use for balance/signing (1 = ETH mainnet).")]
    [SerializeField] private ulong ActiveChainId = 1;

    [Tooltip("If true and running WebGL, try MetaMask extension. Mobile uses WalletConnect.")]
    [SerializeField] private bool WebglForceMetamaskExtension = false;

    [Header("UI")]
    [SerializeField] private Button WalletConnectButton;
    [SerializeField] private Button DisconnectButton;
    [SerializeField] private TextMeshProUGUI AddressText;
    [SerializeField] private TextMeshProUGUI BalanceText;
    [SerializeField] private GameObject WaitingOverlay; // optional overlay while waiting

    // Internal
    private IThirdwebWallet _connectedWallet;
    private bool _isConnecting = false;

    private void Awake()
    {
        if (WalletConnectButton != null)
        {
            WalletConnectButton.onClick.RemoveAllListeners();
            WalletConnectButton.onClick.AddListener(OnConnectClicked);
        }

        if (DisconnectButton != null)
        {
            DisconnectButton.onClick.RemoveAllListeners();
            DisconnectButton.onClick.AddListener(OnDisconnectClicked);
        }

        UpdateUiState();
    }

    private void OnDestroy()
    {
        if (WalletConnectButton != null) WalletConnectButton.onClick.RemoveAllListeners();
        if (DisconnectButton != null) DisconnectButton.onClick.RemoveAllListeners();
    }

    private void UpdateUiState()
    {
        bool connected = _connectedWallet != null;
        if (WalletConnectButton != null) WalletConnectButton.interactable = !_isConnecting && !connected;
        if (DisconnectButton != null) DisconnectButton.gameObject.SetActive(connected);
        if (WaitingOverlay != null) WaitingOverlay.SetActive(_isConnecting);
    }

    private void SetStatusText(string address, string balance)
    {
        if (AddressText != null) AddressText.SetText(!string.IsNullOrEmpty(address) ? address : "Not Connected");
        if (BalanceText != null) BalanceText.SetText(!string.IsNullOrEmpty(balance) ? balance : "0.00");
    }

    private void OnConnectClicked()
    {
        if (_isConnecting) return;
        _ = ConnectAsync();
    }

    private void OnDisconnectClicked()
    {
        _ = DisconnectAsync();
    }

    private WalletOptions BuildOptions()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        var provider = WebglForceMetamaskExtension ? WalletProvider.MetaMaskWallet : WalletProvider.WalletConnectWallet;
#else
        var provider = WalletProvider.WalletConnectWallet; // mobile
#endif
        var options = new WalletOptions(provider: provider, chainId: ActiveChainId);
        return options;
    }

    private async Task ConnectAsync()
    {
        _isConnecting = true;
        UpdateUiState();
        SetStatusText("Connecting...", "");

        try
        {
            var options = BuildOptions();

            Debug.Log("[WalletConnect] Starting ConnectWallet...");
            var wallet = await ThirdwebManager.Instance.ConnectWallet(options);

            if (wallet == null)
            {
                Debug.LogError("[WalletConnect] ConnectWallet returned null.");
                SetStatusText("Not Connected", "0.00");
                return;
            }

            _connectedWallet = wallet;
            Debug.Log("[WalletConnect] Connected. Fetching address & balance...");

            await RefreshAddressAndBalance();

            Debug.Log("[WalletConnect] Ready.");
        }
        catch (Exception ex)
        {
            Debug.LogError("[WalletConnect] Exception while connecting: " + ex.Message);
            SetStatusText("Not Connected", "0.00");
        }
        finally
        {
            _isConnecting = false;
            UpdateUiState();
        }
    }

    private async Task RefreshAddressAndBalance()
    {
        if (_connectedWallet == null)
        {
            SetStatusText("Not Connected", "0.00");
            return;
        }

        try
        {
            // Address
            string address = await _connectedWallet.GetAddress();
            string shortAddress = address;
            try
            {
                if (!string.IsNullOrEmpty(address) && address.Length > 10)
                    shortAddress = $"{address.Substring(0, 6)}...{address.Substring(address.Length - 4)}";
            }
            catch { /* ignore #1# }

            // Balance (native)
            var balance = await _connectedWallet.GetBalance(chainId: ActiveChainId);
            string balanceFormatted = Utils.ToEth(wei: balance.ToString(), decimalsToDisplay: 4, addCommas: true);
            var symbol = "ETH";
            try
            {
                var meta = await Utils.GetChainMetadata(ThirdwebManager.Instance.Client, ActiveChainId);
                if (meta?.NativeCurrency?.Symbol != null) symbol = meta.NativeCurrency.Symbol;
            }
            catch { /* ignore #1# }

            SetStatusText(shortAddress, $"{balanceFormatted} {symbol}");
        }
        catch (Exception ex)
        {
            Debug.LogError("[WalletConnect] Failed to read address/balance: " + ex.Message);
            SetStatusText("Connected", "—");
        }
    }

    private async Task DisconnectAsync()
    {
        if (_connectedWallet == null)
        {
            Debug.Log("[WalletConnect] No wallet to disconnect.");
            return;
        }

        try
        {
            await _connectedWallet.Disconnect();
            Debug.Log("[WalletConnect] Disconnected.");
        }
        catch (Exception ex)
        {
            Debug.LogError("[WalletConnect] Disconnect error: " + ex.Message);
        }
        finally
        {
            _connectedWallet = null;
            SetStatusText("Not Connected", "0.00");
            UpdateUiState();
        }
    }

    // Optional: expose public method to refresh balance/address manually (e.g., call after transactions)
    public async void RefreshButtonPressed()
    {
        if (_connectedWallet == null) return;
        await RefreshAddressAndBalance();
    }
}
*/


//using Siccity.GLTFUtility;
using GLTFast;
using GLTFast.Loading;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Thirdweb;
using Thirdweb.Unity;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;












public class WalletConnectButtonHandler : MonoBehaviour
{
    [Header("Connection")]
    [Tooltip("ChainId to use for balance/signing (1 = ETH mainnet).")]
    [SerializeField] private ulong ActiveChainId = 11155111;
    [Tooltip("NFT Contract Address (ERC721 or ERC1155)")]
    public string contractAddress = "0xAFB6EaFA6b62e5cACF20f4c4a76106BBF9D637ff";

    [Tooltip("If true and running WebGL, try MetaMask extension. Mobile uses WalletConnect.")]
    [SerializeField] private bool WebglForceMetamaskExtension = false;

    [Header("UI")]
    [SerializeField] private Button WalletConnectButton;
    [SerializeField] private Button DisconnectButton;
    [SerializeField] private TextMeshProUGUI AddressText;
    [SerializeField] private TextMeshProUGUI BalanceText;
    [SerializeField] private GameObject WaitingOverlay; // optional overlay while waiting

    [Header("Debug")]
    [Tooltip("Optional UI text to show debug logs. If empty, logs still appear in Console.")]
    [SerializeField] private TextMeshProUGUI DebugText;

    [Tooltip("Optional UI text to show debug logs Of claiming NFT")]
    [SerializeField] private TextMeshProUGUI debugText;

    // Internal
    private IThirdwebWallet _connectedWallet;
    private string ConnectedWalletAddress;
    private bool _isConnecting = false;


    [SerializeField] private Button ClaimNFTButton;

    private void Awake()
    {
        if (WalletConnectButton != null)
        {
            WalletConnectButton.onClick.RemoveAllListeners();
            WalletConnectButton.onClick.AddListener(OnConnectClicked);
        }

        if (DisconnectButton != null)
        {
            DisconnectButton.onClick.RemoveAllListeners();
            DisconnectButton.onClick.AddListener(OnDisconnectClicked);
        }

        if (ClaimNFTButton != null)
        {
            ClaimNFTButton.onClick.RemoveAllListeners();
            ClaimNFTButton.onClick.AddListener(OnClaimButtonPressed);
        }

        UpdateUiState();
    }

    private void OnDestroy()
    {
        if (WalletConnectButton != null) WalletConnectButton.onClick.RemoveAllListeners();
        if (DisconnectButton != null) DisconnectButton.onClick.RemoveAllListeners();
    }

    private void UpdateUiState()
    {
        bool connected = _connectedWallet != null;
        if (WalletConnectButton != null) WalletConnectButton.interactable = !_isConnecting && !connected;
        if (DisconnectButton != null) DisconnectButton.gameObject.SetActive(connected);
        if (WaitingOverlay != null) WaitingOverlay.SetActive(_isConnecting);
    }

    private void SetStatusText(string address, string balance)
    {
        if (AddressText != null) AddressText.SetText(!string.IsNullOrEmpty(address) ? address : "Not Connected");
        if (BalanceText != null) BalanceText.SetText(!string.IsNullOrEmpty(balance) ? balance : "0.00");
    }

    private void OnConnectClicked()
    {
        if (_isConnecting) return;
        _ = ConnectAsync();
    }

    private void OnDisconnectClicked()
    {
        _ = DisconnectAsync();
    }

    private WalletOptions BuildOptions()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        var provider = WebglForceMetamaskExtension ? WalletProvider.MetaMaskWallet : WalletProvider.WalletConnectWallet;
#else
        var provider = WalletProvider.WalletConnectWallet; // mobile
#endif
        var options = new WalletOptions(provider: provider, chainId: ActiveChainId);
        return options;
    }

    private async Task ConnectAsync()
    {
        _isConnecting = true;
        UpdateUiState();
        SetStatusText("Connecting...", "");

        try
        {
            var options = BuildOptions();

            LogDebug("[WalletConnect] Starting ConnectWallet...");
            var wallet = await ThirdwebManager.Instance.ConnectWallet(options);

            if (wallet == null)
            {
                LogErrorMsg("[WalletConnect] ConnectWallet returned null.");
                SetStatusText("Not Connected", "0.00");
                return;
            }

            _connectedWallet = wallet;
            LogDebug("[WalletConnect] Connected. Fetching address & balance...");

            await RefreshAddressAndBalance();

            LogDebug("[WalletConnect] Ready.");
        }
        catch (Exception ex)
        {
            LogErrorMsg("[WalletConnect] Exception while connecting: " + ex.Message);
            SetStatusText("Not Connected", "0.00");
        }
        finally
        {
            _isConnecting = false;
            UpdateUiState();
        }
    }

    private async Task RefreshAddressAndBalance()
    {

        if (_connectedWallet == null)
        {
            SetStatusText("Not Connected", "0.00");
            return;
        }

        try
        {
            // Address
            ConnectedWalletAddress = await _connectedWallet.GetAddress();
            string shortAddress = ConnectedWalletAddress;
            try
            {
                if (!string.IsNullOrEmpty(ConnectedWalletAddress) && ConnectedWalletAddress.Length > 10)
                    shortAddress = $"{ConnectedWalletAddress.Substring(0, 6)}...{ConnectedWalletAddress.Substring(ConnectedWalletAddress.Length - 4)}";
            }
            catch { /* ignore */ }

            // Balance (native)
            var balance = await _connectedWallet.GetBalance(chainId: ActiveChainId);
            string balanceFormatted = Utils.ToEth(wei: balance.ToString(), decimalsToDisplay: 4, addCommas: true);
            var symbol = "ETH";
            try
            {
                var meta = await Utils.GetChainMetadata(ThirdwebManager.Instance.Client, ActiveChainId);
                if (meta?.NativeCurrency?.Symbol != null) symbol = meta.NativeCurrency.Symbol;
            }
            catch { /* ignore */ }

            SetStatusText(shortAddress, $"{balanceFormatted} {symbol}");
        }
        catch (Exception ex)
        {
            LogErrorMsg("[WalletConnect] Failed to read address/balance: " + ex.Message);
            SetStatusText("Connected", "—");
        }


        bool ownsNFTs = await WalletOwnsAnyNFT(ConnectedWalletAddress);

        if (ownsNFTs)
        {
            LogErrorMsg("OwneNFTsFound");
            ClaimNFTButton.enabled = false;
        }
        else
        {
            ClaimNFTButton.enabled = true;
            LogErrorMsg("OwneNFTsNotFound");
        }

    }

    private async Task DisconnectAsync()
    {
        if (_connectedWallet == null)
        {
            LogDebug("[WalletConnect] No wallet to disconnect.");
            return;
        }

        try
        {
            await _connectedWallet.Disconnect();
            LogDebug("[WalletConnect] Disconnected.");
        }
        catch (Exception ex)
        {
            LogErrorMsg("[WalletConnect] Disconnect error: " + ex.Message);
        }
        finally
        {
            _connectedWallet = null;
            SetStatusText("Not Connected", "0.00");
            UpdateUiState();
        }
    }

    // Optional: expose public method to refresh balance/address manually (e.g., call after transactions)
    public async void RefreshButtonPressed()
    {
        if (_connectedWallet == null) return;
        await RefreshAddressAndBalance();
    }

    // ---- New helpers for logging to UI ----
    private void LogDebug(string message)
    {
        UnityEngine.Debug.Log(message);
        if (DebugText != null)
        {
            try { DebugText.SetText(message); } catch { /* ignore UI exceptions */ }
        }
    }

    private void LogErrorMsg(string message)
    {
        UnityEngine.Debug.LogError(message);
        if (DebugText != null)
        {
            try { DebugText.SetText("ERROR: " + message); } catch { /* ignore UI exceptions */ }
        }
    }



    public async Task<bool> WalletOwnsAnyNFT(string walletAddress)
    {
        if (string.IsNullOrEmpty(walletAddress))
        {
            Debug.LogError("[ThirdwebNFTOwnershipChecker] Wallet address is empty!");
            return false;
        }

        if (string.IsNullOrEmpty(contractAddress))
        {
            Debug.LogError("[ThirdwebNFTOwnershipChecker] Contract address is empty!");
            return false;
        }

        try
        {
            var contract = await ThirdwebManager.Instance.GetContract(contractAddress, ActiveChainId);
            if (contract == null)
            {
                Debug.LogError("[ThirdwebNFTOwnershipChecker] Could not load contract.");
                return false;
            }

            // ✅ Fetch all NFTs owned by this wallet
            var balance = await contract.ERC721_BalanceOf(walletAddress);

            bool owns = balance > 0;
            Debug.Log($"[NFTCheckExample] Wallet {walletAddress} owns NFTs? {owns} (Balance: {balance})");
            return owns;

        }
        catch (Exception ex)
        {
            Debug.LogError($"[ThirdwebNFTOwnershipChecker] Error checking NFT ownership: {ex.Message}");
            return false;
        }
    }

    private void SetDebugText(string message)
    {
        if (debugText != null)
        {
            debugText.text = message;
        }
        else
        {
            Debug.LogWarning("[DropClaimCaller] debugText reference is missing in the inspector.");
        }
    }
    public async Task<bool> ClaimOneToSelfAsync()
    {
        try
        {
            if (string.IsNullOrEmpty(contractAddress))
            {
                SetDebugText("Contract address is not set in the inspector.");
                return false;
            }

            // 1) Load contract
            var contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
            if (contract == null)
            {
                SetDebugText("Failed to get contract. Verify contract address and chain ID.");
                return false;
            }

            // 2) Get active wallet
            var wallet = ThirdwebManager.Instance.GetActiveWallet();
            if (wallet == null)
            {
                SetDebugText("No active wallet found. Connect your wallet first.");
                return false;
            }

            // 3) Get wallet address
            string receiver = await wallet.GetAddress();
            if (string.IsNullOrEmpty(receiver))
            {
                SetDebugText("Receiver address is empty.");
                return false;
            }

            // 4) Claim setup
            BigInteger tokenId = 0;
            BigInteger quantity = 1;
            BigInteger weiValue = 0;

            string currency = Constants.NATIVE_TOKEN_ADDRESS;
            BigInteger pricePerToken = BigInteger.Zero;
            var allowlistProof = new object[] { new byte[] { }, BigInteger.Zero, BigInteger.Zero, Constants.ADDRESS_ZERO };
            var data = new byte[] { };

            // 5) Check token existence

            // 6) Claim
            SetDebugText("Claiming NFT...");
            ThirdwebTransactionReceipt receipt = null;

            try
            {
                receipt = await ThirdwebContract.Write(
                    wallet,
                    contract,
                    "claim",
                    weiValue,
                    receiver,
                    tokenId,
                    quantity,
                    currency,
                    pricePerToken,
                    allowlistProof,
                    data
                );
            }
            catch (Exception e)
            {
                SetDebugText($"Claim failed: {e.Message}");
                Debug.LogError(e);
                return false;
            }

            if (receipt != null)
            {
                SetDebugText($"Claim transaction sent: {receipt.TransactionHash}");
                return true;
            }

            SetDebugText("Claim returned null receipt.");
            return false;
        }
        catch (Exception ex)
        {
            SetDebugText("Claim failed: " + ex.Message);
            return false;
        }
    }
    /*    public async Task<bool> ClaimOneToSelfAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(contractAddress))
                {
                    SetDebugText("Contract address is not set in the inspector.");
                    return false;
                }

                // 1) Load contract
                var contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
                if (contract == null)
                {
                    SetDebugText("Failed to get contract. Make sure ThirdwebManager is in the scene and contract address is correct.");
                    return false;
                }

                // 2) Get active wallet (must be connected)
                var wallet = ThirdwebManager.Instance.GetActiveWallet();
                if (wallet == null)
                {
                    SetDebugText("No active wallet found. Connect the wallet first.");
                    return false;
                }

                // 3) Get wallet address (receiver)
                string receiver;
                try
                {
                    receiver = await wallet.GetAddress();
                }
                catch (Exception e)
                {
                    SetDebugText("Failed to get active wallet address: " + e.Message);
                    return false;
                }

                if (string.IsNullOrEmpty(receiver))
                {
                    SetDebugText("Receiver address is empty.");
                    return false;
                }

                // 4) Build params (use exact names/types your contract expects)
                BigInteger tokenId = 0;    // change to the tokenId you want
                BigInteger quantity = 1;   // quantity to claim
                BigInteger weiValue = 0;   // if the claim requires payment, set wei value accordingly

                SetDebugText("Claiming token...");

                // 5) Call the method by name (use the method name present in the ABI, e.g. "claimTo")
                // Note: if your contract uses "claim" instead of "claimTo", change methodName accordingly.
                string methodName = "claim";



                //var receiver = await wallet.GetAddress();
                //var quantity = BigInteger.One;
                var currency = Constants.NATIVE_TOKEN_ADDRESS;
                var pricePerToken = BigInteger.Zero;
                var allowlistProof = new object[] { new byte[] { }, BigInteger.Zero, BigInteger.Zero, Constants.ADDRESS_ZERO };
                var data = new byte[] { };
               // var receipt = await contract.Write(smartAccount, contract, "claim", 0, receiver, quantity, currency, pricePerToken, allowlistProof, data);


                ThirdwebTransactionReceipt receipt = null;
                try
                {
                    // contract.Write(wallet, contract, "methodName", weiValue, params...)
                  //  receipt = await ThirdwebContract.Write(wallet, contract, methodName, weiValue, receiver, tokenId, quantity);
                  receipt = await ThirdwebContract.Write(wallet, contract, methodName, weiValue, receiver, quantity, currency, pricePerToken, allowlistProof, data);
                }
                catch (Exception writeEx)
                {
                    // Save the exception message (often includes revert reason or ABI mismatch text)
                    SetDebugText($"Write call failed: {writeEx.Message}");
                    Debug.LogError(writeEx);
                    return false;
                }


                // 6) Handle result
                if (receipt != null)
                {
                    try
                    {
                        SetDebugText($"Claim transaction sent: {receipt.TransactionHash}");
                    }
                    catch
                    {
                        SetDebugText("Claim transaction sent, but failed to read transaction hash.");
                    }
                    return true;
                }
                else
                {
                    SetDebugText("Claim returned null receipt.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                SetDebugText("Claim failed: " + ex.Message);
                return false;
            }
        }*/

    public async void OnClaimButtonPressed()
    {
        SetDebugText("Claim process started...");

        /*        SetDebugText("Fetching owned NFTs JSON...");
                try
                {
                    // await the Task so exceptions propagate here and you can update UI afterwards
                    await FetchOwnedNftJsonsAsync(maxTokenIdToScan: 2);
                    SetDebugText("✅ Fetch complete.");
                }
                catch (Exception ex)
                {
                    Debug.LogError("Fetch failed: " + ex);
                    SetDebugText("❌ Fetch failed: " + ex.Message);
                }*/



        // StartReplaceForAssignedCharacter();
    }






    [Serializable]
    public class NftAttribute
    {
        public string trait_type;
        public string value;
    }

    [Serializable]
    public class NftTemplate
    {
        public string name;
        public string description;
        public NftAttribute[] attributes;
    }

    [Header("Fetched NFT Fields")]
    public string fetchedName;
    public string fetchedDescription;
    public string fetchedMetaData1;

    public async Task FetchOwnedNftJsonsAsync(int maxTokenIdToScan = 2)
    {
        SetDebugText($"START FetchOwnedNftJsonsAsync maxTokenIdToScan={maxTokenIdToScan}");

        if (string.IsNullOrEmpty(contractAddress))
        {
            SetDebugText("contractAddress not set. Aborting.");
            return;
        }

        // load contract
        ThirdwebContract contract = null;
        try
        {
            contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
            if (contract == null)
            {
                SetDebugText("Failed to load contract. Aborting.");
                return;
            }
            SetDebugText($"Contract loaded: {contract.Address}");
        }
        catch (Exception ex)
        {
            SetDebugText($"Exception while loading contract: {ex.Message}");
            return;
        }

        // get wallet & owner address
        var wallet = ThirdwebManager.Instance.GetActiveWallet();
        if (wallet == null)
        {
            SetDebugText("No active wallet connected. Aborting.");
            return;
        }

        string owner;
        try
        {
            owner = await wallet.GetAddress();
            SetDebugText($"Active wallet address: {owner}");
        }
        catch (Exception e)
        {
            SetDebugText("Failed to read wallet address: " + e.Message);
            return;
        }

        SetDebugText($"Scanning {owner} for tokens 0..{maxTokenIdToScan - 1}");

        for (int i = 0; i < maxTokenIdToScan; i++)
        {
            BigInteger tokenId = new BigInteger(i);
            SetDebugText($"Checking tokenId={tokenId} (index {i})");

            try
            {
                // read balanceOf(owner, tokenId) using the static Read<T> signature
                BigInteger balance = BigInteger.Zero;
                try
                {
                    SetDebugText($"Calling balanceOf for tokenId {tokenId}...");
                    balance = await ThirdwebContract.Read<BigInteger>(contract, "balanceOf", owner, tokenId);
                    SetDebugText($"balanceOf returned: {balance}");
                }
                catch
                {
                    // fallback: try reading as object and parse
                    try
                    {
                        SetDebugText($"balanceOf<BigInteger> failed — trying fallback object read for tokenId {tokenId}...");
                        var balObj = await ThirdwebContract.Read<object>(contract, "balanceOf", owner, tokenId);
                        SetDebugText($"fallback balanceOf raw: {balObj?.ToString() ?? "null"}");
                        if (balObj != null && BigInteger.TryParse(balObj.ToString(), out BigInteger parsed)) balance = parsed;
                        SetDebugText($"parsed fallback balance = {balance}");
                    }
                    catch (Exception exFallback)
                    {
                        SetDebugText($"fallback balanceOf failed for tokenId {tokenId}: {exFallback.Message}. Skipping this token.");
                        continue;
                    }
                }

                if (balance <= 0)
                {
                    SetDebugText($"Owner DOES NOT own tokenId {tokenId} (balance={balance}). Skipping.");
                    continue; // not owned
                }

                SetDebugText($"Owner OWNS tokenId {tokenId} (balance={balance}). Reading uri...");

                // read uri(tokenId)
                string uri = null;
                try
                {
                    AppendDebug($"About to call uri({tokenId}) ...");
                    // call Read with timeout (10s)
                    try
                    {
                        uri = await WithTimeout(ThirdwebContract.Read<string>(contract, "uri", tokenId), 10000);
                        AppendDebug($"uri({tokenId}) returned: {uri ?? "<null>"}");
                    }
                    catch (TimeoutException tex)
                    {
                        AppendDebug($"uri({tokenId}) TIMED OUT: {tex.Message}");
                        continue; // skip this tokenId
                    }
                    catch (Exception readEx)
                    {
                        // show full exception to console and UI
                        AppendDebug($"uri({tokenId}) read failed (exception): {readEx.GetType().Name} : {readEx.Message}");
                        Debug.LogException(readEx);
                        continue;
                    }
                }
                catch (Exception eUriOuter)
                {
                    AppendDebug($"Unexpected error before uri read: {eUriOuter.Message}");
                    Debug.LogException(eUriOuter);
                    continue;
                }

                // normalize ipfs and {id} placeholders (simple)
                try
                {
                    uri = ResolveUriForToken(uri, tokenId);
                    AppendDebug($"Resolved URI: {uri ?? "<null>"}");
                }
                catch (Exception exResolve)
                {
                    AppendDebug($"ResolveUriForToken failed: {exResolve.Message}");
                    Debug.LogException(exResolve);
                    continue;
                }

                // download JSON (with timeout)
                string json = null;
                try
                {
                    if (string.IsNullOrEmpty(uri))
                    {
                        AppendDebug($"Resolved URI empty for token {tokenId} - skipping download.");
                        continue;
                    }

                    AppendDebug($"Downloading metadata JSON from: {uri}");
                    try
                    {
                        json = await WithTimeout(DownloadStringAsync(uri), 15000); // 15s timeout for HTTP
                        AppendDebug($"Downloaded JSON length for token {tokenId}: {(json?.Length ?? 0)}");
                    }
                    catch (TimeoutException td)
                    {
                        AppendDebug($"Download timed out for {uri}: {td.Message}");
                        continue;
                    }
                    catch (Exception dlEx)
                    {
                        AppendDebug($"Download failed for {uri}: {dlEx.GetType().Name}: {dlEx.Message}");
                        Debug.LogException(dlEx);
                        continue;
                    }
                }
                catch (Exception exDlOuter)
                {
                    AppendDebug($"Unexpected error during download: {exDlOuter.Message}");
                    Debug.LogException(exDlOuter);
                    continue;
                }

                // print raw JSON
                // --- NEW: parse JSON template and extract fields ---
                if (!string.IsNullOrEmpty(json))
                {
                    try
                    {
                        // parse to C# class using Unity's JsonUtility
                        var parsed = JsonUtility.FromJson<NftTemplate>(json);

                        // assign to public Unity variables for inspection
                        fetchedName = parsed?.name ?? "";
                        fetchedDescription = parsed?.description ?? "";
                        fetchedMetaData1 = "";

                        // find attribute with trait_type == "MetaData1"
                        if (parsed?.attributes != null)
                        {
                            foreach (var attr in parsed.attributes)
                            {
                                if (attr != null && string.Equals(attr.trait_type, "MetaData1", StringComparison.OrdinalIgnoreCase))
                                {
                                    fetchedMetaData1 = attr.value ?? "";
                                    break;
                                }
                            }
                        }

                        // Print each value as Debug.LogError()
                        Debug.LogError($"[NFT METADATA] Name: {fetchedName}");
                        Debug.LogError($"[NFT METADATA] Description: {fetchedDescription}");
                        Debug.LogError($"[NFT METADATA] MetaData1: {fetchedMetaData1}");
                    }
                    catch (Exception exParse)
                    {
                        AppendDebug($"JSON parsing failed: {exParse.Message}");
                        Debug.LogException(exParse);
                    }
                }
                else
                {
                    AppendDebug($"Downloaded JSON empty for token {tokenId}.");
                }

                // print raw JSON as before
                AppendDebug($"--- Owned tokenId: {tokenId} x{balance} ---\nURI: {uri}\nRaw JSON:\n{(string.IsNullOrEmpty(json) ? "<empty>" : json)}");
            }
            catch (Exception exDlOuter)
            {
                AppendDebug($"Unexpected error during download: {exDlOuter.Message}");
                Debug.LogException(exDlOuter);
                continue;
            }
        }
    }


    // ----------------- helpers -----------------
    private void AppendDebug(string text)
    {
        // log to browser console + in-game UI
        Debug.LogError(text);
        // If SetDebugText replaces text, change to append style. 
        // Example SetDebugText(CurrentText + "\n" + text); 
        // We'll assume SetDebugText replaces, so first read existing text if you have getter; otherwise implement append logic:
        try
        {
            // If you have a field debugTextField or method to get current text, use that.
            // For safety, call SetDebugText for now and Debug.Log will show in browser.
            SetDebugText(text);
        }
        catch
        {
            // fallback: just Debug.Log
            Debug.LogWarning("SetDebugText failed when appending: " + text);
        }
    }

    private async Task<T> WithTimeout<T>(Task<T> task, int timeoutMs)
    {
        var timeoutTask = Task.Delay(timeoutMs);
        var finished = await Task.WhenAny(task, timeoutTask);
        if (finished == timeoutTask)
            throw new TimeoutException($"Operation timed out after {timeoutMs} ms");
        // if task faulted, await it to rethrow the exception
        return await task;
    }
    private string ResolveUriForToken(string uri, BigInteger tokenId)
    {
        if (string.IsNullOrEmpty(uri)) return uri;

        // replace {id} with decimal tokenId if present (simple)
        if (uri.Contains("{id}")) uri = uri.Replace("{id}", tokenId.ToString());

        // ipfs:// -> https gateway
        if (uri.StartsWith("ipfs://"))
        {
            uri = uri.Replace("ipfs://ipfs/", "ipfs://");
            var path = uri.Substring("ipfs://".Length);
            return $"https://ipfs.io/ipfs/{path}";
        }

        return uri;
    }

    private Task<string> DownloadStringAsync(string url)
    {
        var tcs = new TaskCompletionSource<string>();
        if (string.IsNullOrEmpty(url)) { tcs.SetResult(null); return tcs.Task; }

        var uwr = UnityWebRequest.Get(url);
        var op = uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
        op.completed += _ =>
        {
            if (uwr.result == UnityWebRequest.Result.ConnectionError || uwr.result == UnityWebRequest.Result.ProtocolError)
                tcs.SetException(new Exception(uwr.error));
            else
                tcs.SetResult(uwr.downloadHandler.text);
            uwr.Dispose();
        };
#else
    op.completed += _ =>
    {
        if (uwr.isNetworkError || uwr.isHttpError)
            tcs.SetException(new Exception(uwr.error));
        else
            tcs.SetResult(uwr.downloadHandler.text);
        uwr.Dispose();
    };
#endif

        return tcs.Task;
    }

























    // Install com.atteneder.gltfast via Package Manager

    /// <summary>
    /// Try multiple IPFS gateway URL permutations to find and download a GLB for a known filename inside a CID,
    /// then swap the "body" SkinnedMeshRenderer on a provided character with the downloaded model.
    /// </summary>
    /*public class IpfsAutoGlbBodyReplacer : MonoBehaviour
    {
        [Header("IPFS input")]
        [Tooltip("Base IPFS URL you have (CID URL). Example: https://ipfs.io/ipfs/bafybeiel3c7l3fwlwffux7ir2xbxcqhh4n54nuk3r74skok53j5fwq4l74")]
        public string baseIpfsUrl = "";

        [Tooltip("The filename inside that CID you expect (case-sensitive): e.g. NewFoxy2.glb")]
        public string knownFileName = "NewFoxy2.glb";

        [Header("Target character")]
        [Tooltip("Character GameObject that contains a child named 'body' (case-insensitive). That child's SkinnedMeshRenderer will be replaced.")]
        public GameObject targetCharacter;

        [Header("Options")]
        [Tooltip("Destroy the temporary imported object after performing the swap.")]
        public bool destroyImportedTemp = true;

        [Tooltip("If true prints verbose logs.")]
        public bool verbose = true;

        // Public entrypoint for UI button (uses targetCharacter assigned in inspector)
        public void StartReplaceForAssignedCharacter()
        {
            if (targetCharacter == null)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] targetCharacter is not assigned.");
                return;
            }
            StartCoroutine(ReplaceBodyCoroutine(baseIpfsUrl, knownFileName, targetCharacter));
        }

        // Programmatic entrypoint
        public void StartReplaceForCharacter(GameObject character)
        {
            if (character == null)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] StartReplaceForCharacter called with null.");
                return;
            }
            StartCoroutine(ReplaceBodyCoroutine(baseIpfsUrl, knownFileName, character));
        }

            // Main coroutine
            [Obsolete]
            private IEnumerator ReplaceBodyCoroutine(string baseUrl, string filename, GameObject target)
        {
            if (string.IsNullOrEmpty(baseUrl))
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] baseIpfsUrl is empty.");
                yield break;
            }
            if (string.IsNullOrEmpty(filename))
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] knownFileName is empty.");
                yield break;
            }
            if (target == null)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] target is null.");
                yield break;
            }

            // Extract CID if possible
            string cid = ExtractCidFromIpfsUrl(baseUrl);
            if (string.IsNullOrEmpty(cid))
            {
                Debug.LogWarning("[IpfsAutoGlbBodyReplacer] Could not extract CID from base URL. We'll still try base URL as-is.");
            }

            // Candidate gateways and URL patterns
            var gateways = new string[] {
                "https://ipfs.io",
                "https://cloudflare-ipfs.com",
                "https://dweb.link",
                "https://gateway.pinata.cloud"
            };

            var triedUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> candidates = new List<string>();

            // 1) If baseUrl already looks like a direct file (ends with .glb) try it first
            if (baseUrl.EndsWith(".glb", StringComparison.OrdinalIgnoreCase))
                candidates.Add(baseUrl);

            // 2) Try base url as-is (some gateways serve file at the base CID)
            candidates.Add(baseUrl);

            // 3) If we got a CID, try patterns across gateways
            if (!string.IsNullOrEmpty(cid))
            {
                foreach (var gw in gateways)
                {
                    // pattern: gateway + /ipfs/<cid>
                    candidates.Add($"{gw}/ipfs/{cid}");
                    // pattern: gateway + /ipfs/<cid>/<filename>
                    candidates.Add($"{gw}/ipfs/{cid}/{filename}");
                    // escaped filename
                    candidates.Add($"{gw}/ipfs/{cid}/{Uri.EscapeDataString(filename)}");
                    // subdomain gateway style: <cid>.ipfs.dweb.link/<filename> (only for dweb.link and similar)
                    if (gw.Contains("dweb.link"))
                        candidates.Add($"https://{cid}.ipfs.dweb.link/{filename}");
                }
            }

            // 4) Add some common variations for the original base host (if baseUrl has host)
            try
            {
                var u = new Uri(baseUrl);
                string host = u.Scheme + "://" + u.Host;
                candidates.Add(host + u.AbsolutePath); // base as-is
                if (!u.AbsolutePath.EndsWith("/")) candidates.Add(host + u.AbsolutePath + "/");
                if (!string.IsNullOrEmpty(cid))
                {
                    candidates.Add(host + "/ipfs/" + cid + "/" + filename);
                    candidates.Add(host + "/ipfs/" + cid + "/" + Uri.EscapeDataString(filename));
                }
            }
            catch { *//* ignore uri parse issues *//* }

            // Now try each candidate until we find a GLB binary
            byte[] glbBytes = null;
            string successfulUrl = null;
            foreach (var c in candidates)
            {
                if (string.IsNullOrWhiteSpace(c)) continue;
                string tryUrl = c.Trim();
                if (triedUrls.Contains(tryUrl)) continue;
                triedUrls.Add(tryUrl);

                if (verbose) Debug.Log($"[IpfsAutoGlbBodyReplacer] Trying URL: {tryUrl}");

                // Attempt GET
                using (var uwr = UnityWebRequest.Get(tryUrl))
                {
                    uwr.timeout = 30;
                    yield return uwr.SendWebRequest();

    #if UNITY_2020_1_OR_NEWER
                    if (uwr.result != UnityWebRequest.Result.Success)
    #else
                    if (uwr.isNetworkError || uwr.isHttpError)
    #endif
                    {
                        if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] GET failed for: " + tryUrl + "  err: " + uwr.error);
                        // If it's a 200 with HTML content this branch won't run; we'll handle HTML below
                    }
                    else
                    {
                        // got a 200 — inspect content-type
                        string ct = uwr.GetResponseHeader("Content-Type") ?? "";
                        ct = ct.ToLowerInvariant();
                        // If server returned binary GLB or octet-stream, take it
                        if (IsBinaryContentType(ct))
                        {
                            glbBytes = uwr.downloadHandler.data;
                            successfulUrl = tryUrl;
                            if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Binary response found at: " + tryUrl + " content-type: " + ct);
                            break;
                        }

                        // Sometimes gateways return the file even with content-type text/plain or none; check bytes for GLB magic
                        byte[] data = uwr.downloadHandler.data;
                        if (data != null && data.Length >= 4)
                        {
                            // GLB files start with ASCII "glTF" (0x67 0x6C 0x54 0x46)
                            if (data[0] == 0x67 && data[1] == 0x6C && data[2] == 0x54 && data[3] == 0x46)
                            {
                                glbBytes = data;
                                successfulUrl = tryUrl;
                                if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] GLB magic header detected at: " + tryUrl);
                                break;
                            }
                        }

                        // If it's HTML directory listing, try to parse for .glb links
                        string bodyText = uwr.downloadHandler.text;
                        if (!string.IsNullOrEmpty(bodyText) && IsHtmlContentType(ct, bodyText))
                        {
                            if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] HTML directory/listing returned — scanning for .glb links...");
                            string found = FindFirstGlbLinkInHtml(bodyText, tryUrl);
                            if (!string.IsNullOrEmpty(found))
                            {
                                if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Found link in directory HTML: " + found);
                                // Try this found link immediately (note: it may be relative)
                                // perform inner attempt
                                using (var uwr2 = UnityWebRequest.Get(found))
                                {
                                    uwr2.timeout = 30;
                                    yield return uwr2.SendWebRequest();
    #if UNITY_2020_1_OR_NEWER
                                    if (uwr2.result == UnityWebRequest.Result.Success)
    #else
                                    if (!uwr2.isNetworkError && !uwr2.isHttpError)
    #endif
                                    {
                                        var ct2 = uwr2.GetResponseHeader("Content-Type") ?? "";
                                        var data2 = uwr2.downloadHandler.data;
                                        if ((IsBinaryContentType(ct2) || (data2 != null && data2.Length >= 4 && data2[0] == 0x67 && data2[1] == 0x6C && data2[2] == 0x54 && data2[3] == 0x46)) && data2.Length > 0)
                                        {
                                            glbBytes = data2;
                                            successfulUrl = found;
                                            if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Downloaded GLB from parsed link: " + found);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Failed to download parsed GLB link: " + uwr2.error);
                                    }
                                }
                            }
                        }

                        // If we reached here, the GET returned something but not an immediate GLB; continue trying other candidates
                        if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Candidate returned non-GLB content: " + tryUrl + " content-type: " + ct);
                    }
                } // using uwr
            } // foreach candidates

            if (glbBytes == null || glbBytes.Length == 0)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] Could not find or download GLB from any candidate URL. Tried " + candidates.Count + " candidates.");
                yield break;
            }

            if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Successfully downloaded GLB (" + glbBytes.Length + " bytes) from: " + successfulUrl);

            // Load with GLTFast
            var gltf = new GltfImport();
            var loadTask = gltf.LoadGltfBinary(new ArraySegment<byte>(glbBytes));
            while (!loadTask.IsCompleted) yield return null;
            if (!loadTask.Result)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] GLTFast failed to parse the GLB bytes.");
                yield break;
            }

            if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] GLB parsed. Instantiating the imported scene...");

            GameObject importedRoot = new GameObject("ImportedGLB_TempRoot");
            bool instantiated = gltf.InstantiateMainScene(importedRoot.transform);
            if (!instantiated)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] GLTFast failed to instantiate imported scene.");
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }

            if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Instantiated temp root. Searching for source SkinnedMeshRenderer...");

            // Prefer SkinnedMeshRenderer inside the GLB (skinned variant)
            var sourceSmr = importedRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
            Mesh sourceMesh = null;
            Material[] sourceMats = null;
            Transform[] sourceBones = null;
            Transform sourceRootBone = null;

            if (sourceSmr != null)
            {
                sourceMesh = sourceSmr.sharedMesh;
                sourceMats = sourceSmr.sharedMaterials;
                sourceBones = sourceSmr.bones;
                sourceRootBone = sourceSmr.rootBone;
                if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Found SkinnedMeshRenderer in GLB: " + sourceSmr.name);
            }
            else
            {
                // fallback to MeshFilter if GLB has a static mesh
                var mf = importedRoot.GetComponentInChildren<MeshFilter>(true);
                var mr = importedRoot.GetComponentInChildren<MeshRenderer>(true);
                if (mf != null && mf.sharedMesh != null)
                {
                    sourceMesh = mf.sharedMesh;
                    sourceMats = mr != null ? mr.sharedMaterials : null;
                    if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Found static Mesh in GLB: " + mf.name);
                }
                else
                {
                    Debug.LogError("[IpfsAutoGlbBodyReplacer] No mesh found in imported GLB (no SkinnedMeshRenderer or MeshFilter).");
                    if (destroyImportedTemp) Destroy(importedRoot);
                    yield break;
                }
            }

            // locate the "body" child in the target character (case-insensitive)
            var bodyTransform = FindChildByNameRecursive(target.transform, "body");
            if (bodyTransform == null)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] Could not find a child named 'body' under the target character.");
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }

            var targetSmr = bodyTransform.GetComponent<SkinnedMeshRenderer>();
            if (targetSmr == null)
            {
                Debug.LogError("[IpfsAutoGlbBodyReplacer] The 'body' child does not have a SkinnedMeshRenderer component.");
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }

            // Build map of target transforms by name for bone remapping
            var targetTransforms = target.transform.GetComponentsInChildren<Transform>(true);
            var nameToTransform = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in targetTransforms)
                if (!nameToTransform.ContainsKey(t.name)) nameToTransform.Add(t.name, t);

            // If source had bones, remap by name
            if (sourceBones != null && sourceBones.Length > 0)
            {
                var mappedBones = new List<Transform>(sourceBones.Length);
                var missing = new List<string>();
                foreach (var sb in sourceBones)
                {
                    if (sb == null) { mappedBones.Add(null); continue; }
                    if (nameToTransform.TryGetValue(sb.name, out var mapped)) mappedBones.Add(mapped);
                    else { mappedBones.Add(null); missing.Add(sb.name); }
                }

                if (missing.Count > 0) Debug.LogWarning("[IpfsAutoGlbBodyReplacer] Missing bones in target (names not found): " + string.Join(", ", missing));

                // Assign mesh and materials and bones to target
                targetSmr.sharedMesh = sourceMesh;
                if (sourceMats != null && sourceMats.Length > 0) targetSmr.sharedMaterials = sourceMats;
                targetSmr.bones = mappedBones.ToArray();

                // root bone mapping
                if (sourceRootBone != null && nameToTransform.TryGetValue(sourceRootBone.name, out var mappedRoot)) targetSmr.rootBone = mappedRoot;
                else
                {
                    foreach (var b in targetSmr.bones) { if (b != null) { targetSmr.rootBone = b; break; } }
                }

                if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Assigned skinned mesh and remapped bones to target 'body' SkinnedMeshRenderer.");
            }
            else
            {
                // Source has no bones. Assign mesh only (will not animate unless it has matching weights)
                targetSmr.sharedMesh = sourceMesh;
                if (sourceMats != null && sourceMats.Length > 0) targetSmr.sharedMaterials = sourceMats;
                Debug.LogWarning("[IpfsAutoGlbBodyReplacer] Source GLB had no skin; assigned mesh only — it will not animate unless it contains bone weights.");
            }

            // cleanup
            if (destroyImportedTemp) Destroy(importedRoot);
            else importedRoot.SetActive(false);

            if (verbose) Debug.Log("[IpfsAutoGlbBodyReplacer] Body replacement finished.");
        }

        // Helper: tries to extract CID from urls like https://ipfs.io/ipfs/<cid> or https://<cid>.ipfs.dweb.link
        private static string ExtractCidFromIpfsUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            try
            {
                // if contains /ipfs/<cid>
                var m = Regex.Match(url, @"/ipfs/([^/?#]+)", RegexOptions.IgnoreCase);
                if (m.Success) return m.Groups[1].Value;

                // if hostname is <cid>.ipfs.dweb.link
                var u = new Uri(url);
                var host = u.Host;
                var sub = host.Split('.');
                if (sub.Length > 0)
                {
                    // first label could be cid
                    string candidate = sub[0];
                    if (candidate.Length > 10) return candidate;
                }
            }
            catch { *//* ignore *//* }
            return null;
        }

        // Determine if content-type indicates binary/glb
        private static bool IsBinaryContentType(string ct)
        {
            if (string.IsNullOrEmpty(ct)) return false;
            ct = ct.ToLowerInvariant();
            return ct.Contains("application/octet-stream") || ct.Contains("model/gltf-binary") || ct.Contains("application/gltf-buffer") || ct.Contains("application/octetstream");
        }

        // Heuristic to see if body is HTML even if content-type missing
        private static bool IsHtmlContentType(string ct, string bodyText)
        {
            if (!string.IsNullOrEmpty(ct) && ct.Contains("html")) return true;
            if (string.IsNullOrEmpty(bodyText)) return false;
            // quick check for html tags / typical listing
            return bodyText.IndexOf("<html", StringComparison.OrdinalIgnoreCase) >= 0 || bodyText.IndexOf("<a ", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // find first .glb link in HTML listing, returns absolute gateway url where possible
        private static string FindFirstGlbLinkInHtml(string html, string baseUrl)
        {
            if (string.IsNullOrEmpty(html) || string.IsNullOrEmpty(baseUrl)) return null;

            // 1) href="...file.glb"
            var hrefRegex = new Regex(@"href\s*=\s*[""'](?<url>[^""']+?\.glb(?:\?[^""']*)?)[""']", RegexOptions.IgnoreCase);
            var m = hrefRegex.Match(html);
            if (m.Success)
            {
                string url = m.Groups["url"].Value;
                return ToAbsoluteIpfsUrl(url, baseUrl);
            }

            // 2) src="...file.glb"
            var srcRegex = new Regex(@"src\s*=\s*[""'](?<url>[^""']+?\.glb(?:\?[^""']*)?)[""']", RegexOptions.IgnoreCase);
            m = srcRegex.Match(html);
            if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);

            // 3) plain occurrences of /ipfs/<cid>/file.glb
            var ipfsRegex = new Regex(@"(?<url>/ipfs/[^""'\s>]+?\.glb)", RegexOptions.IgnoreCase);
            m = ipfsRegex.Match(html);
            if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);

            // nothing found
            return null;
        }

        // convert relative/absolute ipfs link to absolute http gateway url using baseUrl as fallback
        private static string ToAbsoluteIpfsUrl(string urlOrPath, string baseUrl)
        {
            if (string.IsNullOrEmpty(urlOrPath)) return null;
            urlOrPath = urlOrPath.Trim();

            if (urlOrPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || urlOrPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return urlOrPath;

            // if path starts with /ipfs/
            if (urlOrPath.StartsWith("/ipfs/", StringComparison.OrdinalIgnoreCase))
                return "https://ipfs.io" + urlOrPath; // use ipfs.io as default gateway for absolute ipfs paths

            // if it's just a filename, append to baseUrl (if baseUrl ends with /) or to baseUrl+"/"
            if (!string.IsNullOrEmpty(baseUrl))
            {
                if (baseUrl.EndsWith("/")) return baseUrl + urlOrPath.TrimStart('/');
                else return baseUrl + "/" + urlOrPath.TrimStart('/');
            }

            // fallback assume it's an ipfs path or cid
            return "https://ipfs.io/ipfs/" + urlOrPath;
        }

        // search child recursively (case-insensitive)
        private static Transform FindChildByNameRecursive(Transform parent, string name)
        {
            if (parent == null || string.IsNullOrEmpty(name)) return null;
            if (string.Equals(parent.name, name, StringComparison.OrdinalIgnoreCase)) return parent;
            foreach (Transform child in parent)
            {
                var found = FindChildByNameRecursive(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }
    */






    /*    [Header("Options")]
        public bool destroyImportedTemp = true;
        public bool verbose = true;
        public int requestTimeoutSeconds = 30;

        // safety bounds for fallback scaling
        public float fallbackMinScale = 0.02f;
        public float fallbackMaxScale = 5f;
        // Acceptable ratio range for matrix-method result relative to target size
        public float acceptMinRatio = 0.2f;
        public float acceptMaxRatio = 5f;

        public void StartReplaceForAssignedCharacter()
        {
            targetCharacter = GameEntryPointObject.spawnedCharacter;
            if (targetCharacter == null)
            {
                Debug.LogError("[ReplaceBodyDiag] targetCharacter not assigned.");
                return;
            }
            StartCoroutine(MainCoroutine(baseIpfsUrl, knownFileName, targetCharacter));
        }

        IEnumerator MainCoroutine(string baseUrl, string filename, GameObject targetRoot)
        {
            if (string.IsNullOrEmpty(baseUrl))
            {
                Debug.LogError("[ReplaceBodyDiag] baseUrl empty.");
                yield break;
            }
            if (targetRoot == null)
            {
                Debug.LogError("[ReplaceBodyDiag] targetRoot null.");
                yield break;
            }

            // 1) Download GLB bytes robustly
            var candidates = BuildCandidateUrls(baseUrl, filename);
            byte[] glbBytes = null;
            string usedUrl = null;

            foreach (var url in candidates)
            {
                if (string.IsNullOrWhiteSpace(url)) continue;
                if (verbose) Debug.Log("[ReplaceBodyDiag] Trying: " + url);

                using (var uwr = UnityWebRequest.Get(url))
                {
                    uwr.timeout = requestTimeoutSeconds;
                    yield return uwr.SendWebRequest();

    #if UNITY_2020_1_OR_NEWER
                    if (uwr.result != UnityWebRequest.Result.Success)
    #else
                    if (uwr.isNetworkError || uwr.isHttpError)
    #endif
                    {
                        if (verbose) Debug.Log("[ReplaceBodyDiag] GET failed: " + uwr.error);
                        continue;
                    }

                    var data = uwr.downloadHandler.data;
                    var ct = (uwr.GetResponseHeader("Content-Type") ?? "").ToLowerInvariant();

                    if (data != null && data.Length >= 4 &&
                        data[0] == (byte)'g' && data[1] == (byte)'l' && data[2] == (byte)'T' && data[3] == (byte)'F')
                    {
                        glbBytes = data;
                        usedUrl = url;
                        if (verbose) Debug.Log("[ReplaceBodyDiag] GLB detected at: " + url);
                        break;
                    }

                    if (ct.Contains("application/octet-stream") || ct.Contains("model/gltf-binary") || ct.Contains("model/gltf+json"))
                    {
                        glbBytes = data;
                        usedUrl = url;
                        if (verbose) Debug.Log("[ReplaceBodyDiag] Binary content-type at: " + url + " (" + ct + ")");
                        break;
                    }

                    var text = uwr.downloadHandler.text;
                    if (!string.IsNullOrEmpty(text) && (ct.Contains("html") || text.Contains("<a ")))
                    {
                        var parsed = FindFirstGltfOrGlbLinkInHtml(text, url);
                        if (!string.IsNullOrEmpty(parsed))
                        {
                            if (verbose) Debug.Log("[ReplaceBodyDiag] Found link in listing: " + parsed);
                            using (var uwr2 = UnityWebRequest.Get(parsed))
                            {
                                uwr2.timeout = requestTimeoutSeconds;
                                yield return uwr2.SendWebRequest();
    #if UNITY_2020_1_OR_NEWER
                                if (uwr2.result == UnityWebRequest.Result.Success)
    #else
                                if (!uwr2.isNetworkError && !uwr2.isHttpError)
    #endif
                                {
                                    var d2 = uwr2.downloadHandler.data;
                                    if (d2 != null && d2.Length >= 4 &&
                                        d2[0] == (byte)'g' && d2[1] == (byte)'l' && d2[2] == (byte)'T' && d2[3] == (byte)'F')
                                    {
                                        glbBytes = d2;
                                        usedUrl = parsed;
                                        if (verbose) Debug.Log("[ReplaceBodyDiag] Downloaded GLB from parsed link: " + parsed);
                                        break;
                                    }
                                }
                                else if (verbose) Debug.Log("[ReplaceBodyDiag] parsed link GET failed: " + uwr2.error);
                            }
                        }
                    }
                }
            }

            if (glbBytes == null || glbBytes.Length == 0)
            {
                Debug.LogError("[ReplaceBodyDiag] Could not download GLB bytes.");
                yield break;
            }
            if (verbose) Debug.Log("[ReplaceBodyDiag] Using GLB URL: " + (usedUrl ?? "unknown") + " size=" + glbBytes.Length);

            // 2) Import with GLTFUtility
            GameObject importedRoot = null;
            try
            {
                var settings = new ImportSettings();
                importedRoot = Importer.LoadFromBytes(glbBytes, settings);
                if (importedRoot == null)
                {
                    Debug.LogError("[ReplaceBodyDiag] Importer returned null.");
                    yield break;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[ReplaceBodyDiag] Exception importing GLB: " + ex);
                yield break;
            }
            importedRoot.name = "Imported_TempRoot";

            // 3) Find imported SMR and target SMR
            var importedSmr = importedRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (importedSmr == null)
            {
                Debug.LogError("[ReplaceBodyDiag] Imported model contains NO SkinnedMeshRenderer. Ensure you exported with Skinning ON.");
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }

            var bodyT = FindChildByNameRecursive(targetRoot.transform, "body");
            if (bodyT == null)
            {
                Debug.LogError("[ReplaceBodyDiag] targetCharacter has no child named 'body'.");
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }
            var targetSmr = bodyT.GetComponent<SkinnedMeshRenderer>();
            if (targetSmr == null)
            {
                Debug.LogError("[ReplaceBodyDiag] The 'body' child has no SkinnedMeshRenderer.");
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }

            // 4) Diagnostics: transforms, scales, matrices, bounds
            if (verbose)
            {
                Debug.Log("[ReplaceBodyDiag] importedRoot.lossyScale = " + importedRoot.transform.lossyScale);
                Debug.Log("[ReplaceBodyDiag] importedSmr.transform.localPosition = " + importedSmr.transform.localPosition + " localScale=" + importedSmr.transform.localScale + " lossyScale=" + importedSmr.transform.lossyScale);
                Debug.Log("[ReplaceBodyDiag] targetSmr.transform.localPosition = " + targetSmr.transform.localPosition + " localScale=" + targetSmr.transform.localScale + " lossyScale=" + targetSmr.transform.lossyScale);

                Debug.Log("[ReplaceBodyDiag] importedSmr.localToWorldMatrix:\n" + MatrixToString(importedSmr.transform.localToWorldMatrix));
                Debug.Log("[ReplaceBodyDiag] targetSmr.worldToLocalMatrix:\n" + MatrixToString(targetSmr.transform.worldToLocalMatrix));
            }

            // bone map
            var sourceBones = importedSmr.bones;
            var sourceRootBone = importedSmr.rootBone;
            var targetTransforms = targetRoot.GetComponentsInChildren<Transform>(true);
            var nameToTarget = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in targetTransforms) if (!nameToTarget.ContainsKey(t.name)) nameToTarget.Add(t.name, t);

            List<string> missing = new List<string>();
            for (int i = 0; i < sourceBones.Length; i++)
            {
                var sb = sourceBones[i];
                string sname = sb != null ? sb.name : "<null>";
                if (sb == null) { missing.Add(sname); continue; }
                if (!nameToTarget.ContainsKey(sb.name)) missing.Add(sb.name);
            }
            if (verbose)
            {
                Debug.Log("[ReplaceBodyDiag] Bone-match summary: source bones count=" + sourceBones.Length + ", missingOnTarget=" + missing.Count);
                if (missing.Count > 0) Debug.LogWarning("[ReplaceBodyDiag] Example missing bones: " + string.Join(", ", missing.Take(10)));
            }

            // 5) Try matrix transform approach (exact coordinate mapping)
            Mesh sourceMesh = importedSmr.sharedMesh;
            Mesh targetMesh = targetSmr.sharedMesh;

            if (sourceMesh == null || targetMesh == null)
            {
                Debug.LogError("[ReplaceBodyDiag] source or target mesh null; cannot proceed.");
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }

            // compute M = target.worldToLocal * imported.localToWorld
            UnityEngine.Matrix4x4 M = targetSmr.transform.worldToLocalMatrix * importedSmr.transform.localToWorldMatrix;
            UnityEngine.Matrix4x4 invTransposeM = M.inverse.transpose;

            if (verbose) Debug.Log("[ReplaceBodyDiag] Computed M matrix (target.worldToLocal * imported.localToWorld).");

            // make copy, transform geometry
            Mesh meshMatrix = Instantiate(sourceMesh);
            meshMatrix.name = sourceMesh.name + "_matrixConverted";

            UnityEngine.Vector3[] v = meshMatrix.vertices;
            for (int i = 0; i < v.Length; i++) v[i] = M.MultiplyPoint3x4(v[i]);
            meshMatrix.vertices = v;

            // normals
            UnityEngine.Vector3[] n = meshMatrix.normals;
            if (n != null && n.Length == v.Length)
            {
                for (int i = 0; i < n.Length; i++) n[i] = (invTransposeM.MultiplyVector(n[i])).normalized;
                meshMatrix.normals = n;
            }
            else meshMatrix.RecalculateNormals();

            // tangents
            var tangs = meshMatrix.tangents;
            if (tangs != null && tangs.Length == v.Length)
            {
                UnityEngine.Vector4[] newT = new UnityEngine.Vector4[tangs.Length];
                for (int i = 0; i < tangs.Length; i++)
                {
                    var tVec = new UnityEngine.Vector3(tangs[i].x, tangs[i].y, tangs[i].z);
                    var tTrans = invTransposeM.MultiplyVector(tVec).normalized;
                    newT[i] = new  UnityEngine.Vector4(tTrans.x, tTrans.y, tTrans.z, tangs[i].w);
                }
                meshMatrix.tangents = newT;
            }
            else { try { meshMatrix.RecalculateTangents(); } catch { } }

            // transform bindposes: newBindpose = M * oldBindpose
            var oldBp = meshMatrix.bindposes;
            if (oldBp != null && oldBp.Length > 0)
            {
                UnityEngine.Matrix4x4[] newBp = new UnityEngine.Matrix4x4[oldBp.Length];
                for (int i = 0; i < oldBp.Length; i++) newBp[i] = M * oldBp[i];
                meshMatrix.bindposes = newBp;
            }

            meshMatrix.RecalculateBounds();

            float sourceMaxAfter = MaxComponent(meshMatrix.bounds.size);
            float targetMax = MaxComponent(targetMesh.bounds.size);

            if (verbose)
            {
                Debug.Log($"[ReplaceBodyDiag] After matrix transform: meshMatrix.bounds.size={meshMatrix.bounds.size}, target.bounds.size={targetMesh.bounds.size}");
                Debug.Log($"[ReplaceBodyDiag] ratio = {(sourceMaxAfter > 0 ? targetMax / sourceMaxAfter : float.NaN)}");
            }

            float ratio = (sourceMaxAfter > 0f) ? (targetMax / sourceMaxAfter) : float.NaN;

            bool useMatrixResult = false;
            if (!float.IsNaN(ratio) && ratio > acceptMinRatio && ratio < acceptMaxRatio)
            {
                useMatrixResult = true;
                if (verbose) Debug.Log("[ReplaceBodyDiag] Matrix result within acceptable ratio -> will assign matrix-transformed mesh.");
            }
            else
            {
                if (verbose) Debug.LogWarning($"[ReplaceBodyDiag] Matrix result ratio out of acceptable range ({acceptMinRatio}..{acceptMaxRatio}) -> will fallback to bone-scale method.");
            }

            // 6) If matrix ok -> assign, else fallback to bone-based uniform scaling (safe, median)
            Mesh meshToAssign = null;
            if (useMatrixResult)
            {
                meshToAssign = meshMatrix;
            }
            else
            {
                // fallback: compute median bone-length scale
                var sourceBonesList = sourceBones;
                var mappedBones = new Transform[sourceBonesList.Length];
                for (int i = 0; i < sourceBonesList.Length; i++)
                {
                    var sb = sourceBonesList[i];
                    if (sb == null) continue;
                    if (nameToTarget.TryGetValue(sb.name, out var mapped)) mappedBones[i] = mapped;
                }

                List<float> ratios = new List<float>();
                for (int i = 0; i < sourceBonesList.Length; i++)
                {
                    var sb = sourceBonesList[i];
                    var tb = mappedBones.Length > i ? mappedBones[i] : null;
                    if (sb == null || tb == null) continue;
                    var sbp = sb.parent;
                    var tbp = tb.parent;
                    if (sbp == null || tbp == null) continue;
                    float sLen = UnityEngine.Vector3.Distance(sb.position, sbp.position);
                    float tLen = UnityEngine.Vector3.Distance(tb.position, tbp.position);
                    if (sLen <= 1e-6f || tLen <= 1e-6f) continue;
                    ratios.Add(tLen / sLen);
                }

                float scale = 1f;
                if (ratios.Count >= 3)
                {
                    var sorted = ratios.OrderBy(x => x).ToArray();
                    scale = sorted[sorted.Length / 2]; // median
                    if (verbose) Debug.Log($"[ReplaceBodyDiag] bone median scale = {scale:F6} from {ratios.Count} samples");
                }
                else
                {
                    // final fallback: bounds ratio
                    UnityEngine.Vector3 importedRootScale = importedRoot.transform.lossyScale;
                    UnityEngine.Vector3 effSource = UnityEngine.Vector3.Scale(sourceMesh.bounds.size, importedRootScale);
                    float sMax = MaxComponent(effSource);
                    float tMax = MaxComponent(targetMesh.bounds.size);
                    if (sMax > 1e-6f && tMax > 1e-6f) scale = tMax / sMax;
                    if (verbose) Debug.Log("[ReplaceBodyDiag] Bone fallback insufficient; using bounds ratio scale = " + scale);
                }

                // clamp
                scale = Mathf.Clamp(scale, fallbackMinScale, fallbackMaxScale);
                if (verbose) Debug.Log($"[ReplaceBodyDiag] final fallback uniform scale (clamped) = {scale:F6}");

                // create scaled copy and adjust bindposes
                meshToAssign = Instantiate(sourceMesh);
                meshToAssign.name = sourceMesh.name + "_fallbackScaled";

                var verts = meshToAssign.vertices;
                for (int i = 0; i < verts.Length; i++) verts[i] = verts[i] * scale;
                meshToAssign.vertices = verts;

                // adjust bindposes by inverse-scale
                var bp = meshToAssign.bindposes;
                if (bp != null && bp.Length > 0)
                {
                    UnityEngine.Matrix4x4 invS = UnityEngine.Matrix4x4.Scale(new UnityEngine.Vector3(1f / scale, 1f / scale, 1f / scale));
                    for (int i = 0; i < bp.Length; i++) bp[i] = invS * bp[i];
                    meshToAssign.bindposes = bp;
                }

                meshToAssign.RecalculateNormals();
                try { meshToAssign.RecalculateTangents(); } catch { }
                meshToAssign.RecalculateBounds();
                if (verbose) Debug.Log("[ReplaceBodyDiag] Created fallback-scaled mesh.");
            }

            // final bone mapping for target assignment (map source bone names -> target transforms)
            var finalMappedBones = new Transform[sourceBones.Length];
            List<string> missingBonesFinal = new List<string>();
            for (int i = 0; i < sourceBones.Length; i++)
            {
                var sb = sourceBones[i];
                if (sb == null) { finalMappedBones[i] = null; continue; }
                if (nameToTarget.TryGetValue(sb.name, out var map)) finalMappedBones[i] = map;
                else { finalMappedBones[i] = null; missingBonesFinal.Add(sb.name); }
            }

            // print final bone-match
            if (verbose)
            {
                Debug.Log("[ReplaceBodyDiag] Final bone-match report:");
                for (int i = 0; i < sourceBones.Length; i++)
                {
                    string sname = sourceBones[i] != null ? sourceBones[i].name : "<null>";
                    string mname = finalMappedBones[i] != null ? finalMappedBones[i].name : "<MISSING>";
                    Debug.Log($"  [{i}] {sname} => {mname}");
                }
                if (missingBonesFinal.Count > 0) Debug.LogWarning("[ReplaceBodyDiag] Missing bones on target: " + string.Join(", ", missingBonesFinal.Take(20)));
            }

            // assign mesh, materials, bones, rootBone
            try
            {
                targetSmr.sharedMesh = meshToAssign;
                if (importedSmr.sharedMaterials != null && importedSmr.sharedMaterials.Length > 0) targetSmr.sharedMaterials = importedSmr.sharedMaterials;
                targetSmr.bones = finalMappedBones;

                if (sourceRootBone != null && nameToTarget.TryGetValue(sourceRootBone.name, out var mappedRootBone))
                {
                    targetSmr.rootBone = mappedRootBone;
                }
                else
                {
                    foreach (var b in finalMappedBones) if (b != null) { targetSmr.rootBone = b; break; }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[ReplaceBodyDiag] Exception assigning final mesh/bones: " + ex);
                if (destroyImportedTemp) Destroy(importedRoot);
                yield break;
            }

            if (destroyImportedTemp)
            {
                try { Destroy(importedRoot); } catch { }
            }
            else importedRoot.SetActive(false);

            Debug.Log("[ReplaceBodyDiag] Replacement finished. Check animations now.");
            yield break;
        }

        // Helper util: returns max absolute component of vector
        static float MaxComponent(UnityEngine.Vector3 v) => Math.Max(Math.Max(Math.Abs(v.x), Math.Abs(v.y)), Math.Abs(v.z));

        static string MatrixToString(UnityEngine.Matrix4x4 m)
        {
            return string.Format(
                "{0,8:F4} {1,8:F4} {2,8:F4} {3,8:F4}\n{4,8:F4} {5,8:F4} {6,8:F4} {7,8:F4}\n{8,8:F4} {9,8:F4} {10,8:F4} {11,8:F4}\n{12,8:F4} {13,8:F4} {14,8:F4} {15,8:F4}",
                m.m00, m.m01, m.m02, m.m03,
                m.m10, m.m11, m.m12, m.m13,
                m.m20, m.m21, m.m22, m.m23,
                m.m30, m.m31, m.m32, m.m33
            );
        }

        // ---------- small helpers (reused) ----------
        static List<string> BuildCandidateUrls(string baseUrl, string filename)
        {
            var list = new List<string>();
            if (!string.IsNullOrEmpty(baseUrl)) list.Add(baseUrl);
            if (!string.IsNullOrEmpty(filename))
            {
                if (baseUrl.EndsWith("/")) list.Add(baseUrl + filename);
                else list.Add(baseUrl + "/" + filename);
            }
            var cid = ExtractCidFromIpfsUrl(baseUrl);
            if (!string.IsNullOrEmpty(cid))
            {
                list.Add($"https://ipfs.io/ipfs/{cid}/{filename}");
                list.Add($"https://cloudflare-ipfs.com/ipfs/{cid}/{filename}");
                list.Add($"https://dweb.link/ipfs/{cid}/{filename}");
                list.Add($"https://gateway.pinata.cloud/ipfs/{cid}/{filename}");
                list.Add($"https://ipfs.io/ipfs/{cid}");
                list.Add($"https://cloudflare-ipfs.com/ipfs/{cid}");
                list.Add($"https://{cid}.ipfs.dweb.link/{filename}");
            }
            return list;
        }

        static string ExtractCidFromIpfsUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            try
            {
                var m = Regex.Match(url, @"/ipfs/([^/?#]+)", RegexOptions.IgnoreCase);
                if (m.Success) return m.Groups[1].Value;
                var u = new Uri(url);
                var host = u.Host;
                var parts = host.Split('.');
                if (parts.Length > 0)
                {
                    var cand = parts[0];
                    if (cand.Length > 10) return cand;
                }
            }
            catch { }
            return null;
        }

        static string FindFirstGltfOrGlbLinkInHtml(string html, string baseUrl)
        {
            if (string.IsNullOrEmpty(html)) return null;
            var href = new Regex(@"href\s*=\s*[""'](?<url>[^""']+?\.(glb|gltf)(?:\?[^""']*)?)[""']", RegexOptions.IgnoreCase);
            var m = href.Match(html);
            if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
            var src = new Regex(@"src\s*=\s*[""'](?<url>[^""']+?\.(glb|gltf)(?:\?[^""']*)?)[""']", RegexOptions.IgnoreCase);
            m = src.Match(html);
            if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
            var ipfs = new Regex(@"(?<url>/ipfs/[^""'\s>]+?\.(glb|gltf))", RegexOptions.IgnoreCase);
            m = ipfs.Match(html);
            if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
            return null;
        }

        static string ToAbsoluteIpfsUrl(string urlOrPath, string baseUrl)
        {
            if (string.IsNullOrEmpty(urlOrPath)) return null;
            urlOrPath = urlOrPath.Trim();
            if (urlOrPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || urlOrPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return urlOrPath;
            if (urlOrPath.StartsWith("/ipfs/", StringComparison.OrdinalIgnoreCase)) return "https://ipfs.io" + urlOrPath;
            if (!string.IsNullOrEmpty(baseUrl))
            {
                if (baseUrl.EndsWith("/")) return baseUrl + urlOrPath.TrimStart('/');
                else return baseUrl + "/" + urlOrPath.TrimStart('/');
            }
            return "https://ipfs.io/ipfs/" + urlOrPath;
        }

        static Transform FindChildByNameRecursive(Transform parent, string name)
        {
            if (parent == null || string.IsNullOrEmpty(name)) return null;
            if (string.Equals(parent.name, name, StringComparison.OrdinalIgnoreCase)) return parent;
            foreach (Transform child in parent)
            {
                var found = FindChildByNameRecursive(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }

    */








    // public GameEntryPoint GameEntryPointObject;

    [Header("IPFS input")]
    public string baseIpfsUrl = "https://ipfs.io/ipfs/bafybeifina4x7lfbmykntgjqq7ntgjzlrtsj75yazihwxdtcucybgbptwe";
    public string knownFileName = "NewFoxy2.glb";
    public string targetTextureName = "Base_testure.005"; // Exact texture name to find in GLB

    [Header("Target character")]
    public GameObject targetCharacter;

    [Header("Options")]
    public bool destroyImportedTemp = true;
    public bool verbose = true;
    public int requestTimeoutSeconds = 30;

    [Header("WebGL Fix - if texture swap doesn't work")]
    [Tooltip("If body is still pink, enable this to clone entire material instead")]
    public bool cloneMaterialInsteadOfSwap = false;

    static readonly string[] gatewayPatterns = new string[]
    {
        "{0}",
        "https://ipfs.io/ipfs/{0}",
        "https://cloudflare-ipfs.com/ipfs/{0}",
        "https://dweb.link/ipfs/{0}",
        "https://gateway.pinata.cloud/ipfs/{0}",
        "https://{0}.ipfs.dweb.link/{1}"
    };

    // Call this from button - will use GameEntryPointObject.spawnedCharacter
    public void StartReplaceForAssignedCharacter()
    {

        
        // targetCharacter = GameEntryPointObject != null ? GameEntryPointObject.spawnedCharacter : targetCharacter;
        //
        // if (targetCharacter == null)
        // {
        //     Debug.LogError("[WebGLBodyReplacer] targetCharacter not assigned. Make sure character is spawned first!");
        //     return;
        // }
        //
        // Debug.LogError($"[WebGLBodyReplacer] Starting replacement for character: {targetCharacter.name}");
        // StartCoroutine(DownloadImportAndAssignCoroutine(baseIpfsUrl, knownFileName, targetCharacter));
    }

    // Call this from button - pass specific character
    public void StartReplaceForCharacter(GameObject character)
    {
        if (character == null)
        {
            Debug.LogError("[WebGLBodyReplacer] character parameter is null. Cannot replace body.");
            return;
        }

        Debug.LogError($"[WebGLBodyReplacer] Starting replacement for specific character: {character.name}");
        StartCoroutine(DownloadImportAndAssignCoroutine(baseIpfsUrl, knownFileName, character));
    }

    private IEnumerator DownloadImportAndAssignCoroutine(string baseUrl, string filename, GameObject targetRoot)
    {
        if (string.IsNullOrEmpty(baseUrl)) { Debug.LogError("[WebGLBodyReplacer] baseUrl empty."); yield break; }
        if (targetRoot == null) { Debug.LogError("[WebGLBodyReplacer] targetRoot null."); yield break; }

        Debug.LogError($"[WebGLBodyReplacer] ========== PROCESSING CHARACTER: {targetRoot.name} ==========");

        Texture downloadedTexture = null;

        // --- download GLB bytes ---
        var candidates = BuildCandidateUrls(baseUrl, filename);
        byte[] glbBytes = null;
        string usedUrl = null;

        foreach (var url in candidates)
        {
            if (string.IsNullOrWhiteSpace(url)) continue;
            if (verbose) Debug.Log("[WebGLBodyReplacer] Trying: " + url);

            using (var uwr = UnityWebRequest.Get(url))
            {
                uwr.timeout = requestTimeoutSeconds;
                yield return uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
                if (uwr.result != UnityWebRequest.Result.Success)
#else
                if (uwr.isNetworkError || uwr.isHttpError)
#endif
                {
                    if (verbose) Debug.Log("[WebGLBodyReplacer] GET failed: " + uwr.error);
                    continue;
                }

                var data = uwr.downloadHandler.data;
                if (data != null && data.Length >= 4 &&
                    data[0] == (byte)'g' && data[1] == (byte)'l' && data[2] == (byte)'T' && data[3] == (byte)'F')
                {
                    glbBytes = data;
                    usedUrl = url;
                    if (verbose) Debug.Log("[WebGLBodyReplacer] GLB found at: " + url);
                    break;
                }
            }
        }

        if (glbBytes == null || glbBytes.Length == 0)
        {
            Debug.LogError("[WebGLBodyReplacer] Could not download GLB bytes.");
            yield break;
        }

        // --- import via glTFast ---
        GameObject importedRoot = new GameObject("Imported_TempRoot");

        var importSettings = new ImportSettings
        {
            GenerateMipMaps = true,
            AnisotropicFilterLevel = 1,
            NodeNameMethod = NameImportMethod.OriginalUnique
        };

        var gltf = new GltfImport();
        var loadTask = gltf.LoadGltfBinary(glbBytes, null, importSettings);

        while (!loadTask.IsCompleted) yield return null;

        if (loadTask.IsFaulted || loadTask.Exception != null)
        {
            Debug.LogError("[WebGLBodyReplacer] glTFast load failed: " + (loadTask.Exception?.ToString() ?? "Unknown error"));
            Destroy(importedRoot);
            yield break;
        }

        if (!gltf.LoadingDone)
        {
            Debug.LogError("[WebGLBodyReplacer] glTFast loading not completed.");
            Destroy(importedRoot);
            yield break;
        }

        var instantiator = new GameObjectInstantiator(gltf, importedRoot.transform);
        var instantiateTask = gltf.InstantiateMainSceneAsync(instantiator);

        while (!instantiateTask.IsCompleted) yield return null;

        if (instantiateTask.IsFaulted || instantiateTask.Exception != null)
        {
            Debug.LogError("[WebGLBodyReplacer] glTFast instantiation failed: " + (instantiateTask.Exception?.ToString() ?? "Unknown error"));
            Destroy(importedRoot);
            yield break;
        }

        if (importedRoot == null || importedRoot.transform.childCount == 0)
        {
            Debug.LogError("[WebGLBodyReplacer] glTFast instantiation returned empty root.");
            Destroy(importedRoot);
            yield break;
        }

        if (verbose) Debug.Log("[WebGLBodyReplacer] glTFast import successful!");

        // CRITICAL: Wait for textures to be fully loaded (especially in WebGL)
        Debug.LogError("[WebGLBodyReplacer] Waiting for textures to load...");
        yield return new WaitForSeconds(0.5f); // Give textures time to load in WebGL
        yield return null; // Extra frame

        // --- FIND TEXTURE BY NAME (Multiple search methods for WebGL compatibility) ---
        Debug.LogError($"[WebGLBodyReplacer] Searching for texture: '{targetTextureName}'");

        // METHOD 1: Search in all materials
        Renderer[] importedRenderers = importedRoot.GetComponentsInChildren<Renderer>(true);
        List<Texture> allFoundTextures = new List<Texture>();

        Debug.LogError($"[WebGLBodyReplacer] Method 1: Checking {importedRenderers.Length} renderers...");

        foreach (var rend in importedRenderers)
        {
            if (rend == null || rend.sharedMaterials == null) continue;

            Debug.LogError($"[WebGLBodyReplacer]   Renderer: {rend.name}, Materials: {rend.sharedMaterials.Length}");

            foreach (var mat in rend.sharedMaterials)
            {
                if (mat == null)
                {
                    Debug.LogError($"[WebGLBodyReplacer]     Material is NULL");
                    continue;
                }

                Debug.LogError($"[WebGLBodyReplacer]     Material: {mat.name}, Shader: {mat.shader?.name ?? "NULL"}");

                // Try ALL common texture property names
                string[] textureProps = new string[]
                {
                    "_BaseColorTexture", "_MainTex", "_BaseMap", "_AlbedoMap", "_Diffuse",
                    "_BaseColor", "_Albedo", "baseColorTexture", "_Texture", "_Tex",
                    "_EmissionMap", "_BumpMap", "_MetallicGlossMap"
                };

                foreach (string propName in textureProps)
                {
                    try
                    {
                        if (mat.HasProperty(propName))
                        {
                            Texture tex = mat.GetTexture(propName);
                            if (tex != null && !allFoundTextures.Contains(tex))
                            {
                                allFoundTextures.Add(tex);
                                Debug.LogError($"[WebGLBodyReplacer]       Property '{propName}': Texture '{tex.name}'");

                                if (tex.name.Equals(targetTextureName, StringComparison.OrdinalIgnoreCase) ||
                                    tex.name.IndexOf(targetTextureName, StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    downloadedTexture = tex;
                                    Debug.LogError($"[WebGLBodyReplacer] ✓✓✓ FOUND TARGET in property '{propName}': {tex.name}");
                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"[WebGLBodyReplacer]       Error checking '{propName}': {ex.Message}");
                    }
                }

                // Also try mainTexture
                try
                {
                    if (mat.mainTexture != null && !allFoundTextures.Contains(mat.mainTexture))
                    {
                        allFoundTextures.Add(mat.mainTexture);
                        Debug.LogError($"[WebGLBodyReplacer]       mainTexture: '{mat.mainTexture.name}'");

                        if (mat.mainTexture.name.Equals(targetTextureName, StringComparison.OrdinalIgnoreCase) ||
                            mat.mainTexture.name.IndexOf(targetTextureName, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            downloadedTexture = mat.mainTexture;
                            Debug.LogError($"[WebGLBodyReplacer] ✓✓✓ FOUND TARGET via mainTexture: {mat.mainTexture.name}");
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[WebGLBodyReplacer]       Error checking mainTexture: {ex.Message}");
                }

                if (downloadedTexture != null) break;
            }
            if (downloadedTexture != null) break;
        }

        // METHOD 2: Search ALL Texture2D objects that were just created
        if (downloadedTexture == null)
        {
            Debug.LogError("[WebGLBodyReplacer] Method 2: Searching all Texture2D objects...");

            Texture2D[] allTextures = Resources.FindObjectsOfTypeAll<Texture2D>();
            Debug.LogError($"[WebGLBodyReplacer]   Found {allTextures.Length} total Texture2D objects in scene");

            int checkedCount = 0;
            foreach (var tex in allTextures)
            {
                if (tex == null) continue;

                // Skip built-in Unity textures and system textures
                string texName = tex.name;
                if (string.IsNullOrEmpty(texName)) continue;
                if (texName.StartsWith("Font") || texName.StartsWith("Default") ||
                    texName.StartsWith("Unity") || texName.StartsWith("UI") ||
                    tex.hideFlags != HideFlags.None)
                    continue;

                checkedCount++;
                Debug.LogError($"[WebGLBodyReplacer]   [{checkedCount}] Texture: '{texName}' ({tex.width}x{tex.height})");

                if (!allFoundTextures.Contains(tex))
                    allFoundTextures.Add(tex);

                if (texName.Equals(targetTextureName, StringComparison.OrdinalIgnoreCase) ||
                    texName.IndexOf(targetTextureName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    downloadedTexture = tex;
                    Debug.LogError($"[WebGLBodyReplacer] ✓✓✓ FOUND TARGET via FindObjectsOfTypeAll: {texName}");
                    break;
                }
            }

            Debug.LogError($"[WebGLBodyReplacer]   Checked {checkedCount} non-system textures");
        }

        // METHOD 3: Try partial name matching (in case texture name has suffix/prefix)
        if (downloadedTexture == null && !string.IsNullOrEmpty(targetTextureName))
        {
            Debug.LogError("[WebGLBodyReplacer] Method 3: Trying partial name matching...");

            string baseName = targetTextureName.Split('.')[0]; // Get "Base_testure" from "Base_testure.005"
            Debug.LogError($"[WebGLBodyReplacer]   Base name: '{baseName}'");

            foreach (var tex in allFoundTextures)
            {
                if (tex == null) continue;

                if (tex.name.IndexOf(baseName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    downloadedTexture = tex;
                    Debug.LogError($"[WebGLBodyReplacer] ✓✓✓ FOUND via partial match: '{tex.name}' matches '{baseName}'");
                    break;
                }
            }
        }

        // FINAL: List everything we found
        if (downloadedTexture == null)
        {
            Debug.LogError($"[WebGLBodyReplacer] ❌ FAILED to find '{targetTextureName}'");
            Debug.LogError($"[WebGLBodyReplacer] All textures found ({allFoundTextures.Count} total):");

            for (int i = 0; i < allFoundTextures.Count; i++)
            {
                Debug.LogError($"[WebGLBodyReplacer]   [{i}] Name: '{allFoundTextures[i].name}', Size: {allFoundTextures[i].width}x{allFoundTextures[i].height}");
            }

            // Use first texture as fallback
            if (allFoundTextures.Count > 0)
            {
                downloadedTexture = allFoundTextures[0];
                Debug.LogError($"[WebGLBodyReplacer] Using FALLBACK texture: {downloadedTexture.name}");
            }
            else
            {
                Debug.LogError("[WebGLBodyReplacer] ❌❌❌ CRITICAL ERROR: NO TEXTURES FOUND IN GLB AT ALL!");
                Destroy(importedRoot);
                yield break;
            }
        }

        // --- find imported mesh ---
        var importedSmr = importedRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
        Mesh importedMesh = null;
        bool importedHasSkin = false;
        Transform[] importedBones = null;
        Transform importedRootBone = null;

        if (importedSmr != null)
        {
            importedMesh = importedSmr.sharedMesh;
            importedHasSkin = (importedMesh != null && importedMesh.bindposes != null && importedMesh.bindposes.Length > 0);
            importedBones = importedSmr.bones;
            importedRootBone = importedSmr.rootBone;
        }
        else
        {
            var mf = importedRoot.GetComponentInChildren<MeshFilter>(true);
            if (mf != null && mf.sharedMesh != null)
            {
                importedMesh = mf.sharedMesh;
                importedHasSkin = false;
            }
            else
            {
                Debug.LogError("[WebGLBodyReplacer] No mesh found in GLB.");
                Destroy(importedRoot);
                yield break;
            }
        }

        if (importedMesh == null)
        {
            Debug.LogError("[WebGLBodyReplacer] importedMesh null.");
            Destroy(importedRoot);
            yield break;
        }

        // --- find target body ---
        var bodyT = FindChildByNameRecursive(targetRoot.transform, "body");
        if (bodyT == null)
        {
            Debug.LogError("[WebGLBodyReplacer] Could not find 'body' child.");
            Destroy(importedRoot);
            yield break;
        }

        var targetSmr = bodyT.GetComponent<SkinnedMeshRenderer>();
        if (targetSmr == null)
        {
            Debug.LogError("[WebGLBodyReplacer] Target 'body' has no SkinnedMeshRenderer.");
            Destroy(importedRoot);
            yield break;
        }

        Mesh targetMesh = targetSmr.sharedMesh;
        if (targetMesh == null)
        {
            Debug.LogError("[WebGLBodyReplacer] Target SMR has no mesh.");
            Destroy(importedRoot);
            yield break;
        }

        // --- assign mesh and texture ---
        if (importedHasSkin)
        {
            var targetTransforms = targetRoot.GetComponentsInChildren<Transform>(true);
            var nameToTarget = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in targetTransforms)
                if (!nameToTarget.ContainsKey(t.name))
                    nameToTarget.Add(t.name, t);

            Transform[] mappedBones = new Transform[importedBones != null ? importedBones.Length : 0];

            if (importedBones != null)
            {
                for (int i = 0; i < importedBones.Length; i++)
                {
                    var sb = importedBones[i];
                    if (sb == null) { mappedBones[i] = null; continue; }
                    if (nameToTarget.TryGetValue(sb.name, out var mapped))
                        mappedBones[i] = mapped;
                    else
                        mappedBones[i] = null;
                }
            }

            targetSmr.sharedMesh = importedMesh;

            // SWAP TEXTURE on this character only
            if (downloadedTexture != null)
                SwapTextureOnMaterial(targetSmr, downloadedTexture);

            if (mappedBones != null && mappedBones.Length > 0)
                targetSmr.bones = mappedBones;

            if (importedRootBone != null && nameToTarget.TryGetValue(importedRootBone.name, out var mappedRoot))
                targetSmr.rootBone = mappedRoot;

            if (destroyImportedTemp) Destroy(importedRoot);
            Debug.LogError($"[WebGLBodyReplacer] ========== COMPLETED: {targetRoot.name} ==========");
            yield break;
        }

        // Unskinned - vertex replacement
        Transform importedMeshTransform = (importedSmr != null) ? importedSmr.transform :
            importedRoot.GetComponentInChildren<MeshFilter>(true).transform;

        UnityEngine.Matrix4x4 M = targetSmr.transform.worldToLocalMatrix * importedMeshTransform.localToWorldMatrix;
        UnityEngine.Matrix4x4 invTransposeM = M.inverse.transpose;

        UnityEngine.Vector3[] importVerts = importedMesh.vertices;
        UnityEngine.Vector3[] importNormals = importedMesh.normals;
        UnityEngine.Vector4[] importTangents = importedMesh.tangents;

        if (importVerts == null || importVerts.Length != targetMesh.vertexCount)
        {
            Debug.LogError($"[WebGLBodyReplacer] Vertex mismatch: {importVerts?.Length} vs {targetMesh.vertexCount}");
            Destroy(importedRoot);
            yield break;
        }

        UnityEngine.Vector3[] newVerts = new UnityEngine.Vector3[importVerts.Length];
        for (int i = 0; i < importVerts.Length; i++)
            newVerts[i] = M.MultiplyPoint3x4(importVerts[i]);

        UnityEngine.Vector3[] newNormals = null;
        if (importNormals != null && importNormals.Length == importVerts.Length)
        {
            newNormals = new UnityEngine.Vector3[importNormals.Length];
            for (int i = 0; i < importNormals.Length; i++)
                newNormals[i] = (invTransposeM.MultiplyVector(importNormals[i])).normalized;
        }

        UnityEngine.Vector4[] newTangents = null;
        if (importTangents != null && importTangents.Length == importVerts.Length)
        {
            newTangents = new UnityEngine.Vector4[importTangents.Length];
            for (int i = 0; i < importTangents.Length; i++)
            {
                var t = new UnityEngine.Vector3(importTangents[i].x, importTangents[i].y, importTangents[i].z);
                var tt = invTransposeM.MultiplyVector(t).normalized;
                newTangents[i] = new UnityEngine.Vector4(tt.x, tt.y, tt.z, importTangents[i].w);
            }
        }

        Mesh newMesh = Instantiate(targetMesh);
        newMesh.name = targetMesh.name + "_replaced";
        newMesh.vertices = newVerts;
        if (newNormals != null) newMesh.normals = newNormals;
        else newMesh.RecalculateNormals();
        if (newTangents != null) newMesh.tangents = newTangents;
        else { try { newMesh.RecalculateTangents(); } catch { } }

        var targetBindposes = targetMesh.bindposes;
        var targetBoneWeights = targetMesh.boneWeights;
        if (targetBindposes != null && targetBindposes.Length > 0 &&
            targetBoneWeights != null && targetBoneWeights.Length == newMesh.vertexCount)
        {
            newMesh.bindposes = targetBindposes;
            newMesh.boneWeights = targetBoneWeights;
        }

        newMesh.RecalculateBounds();
        newMesh.UploadMeshData(false);

        // SWAP TEXTURE on this character only
        if (downloadedTexture != null)
            SwapTextureOnMaterial(targetSmr, downloadedTexture);

        targetSmr.sharedMesh = newMesh;

        if (destroyImportedTemp) Destroy(importedRoot);
        else importedRoot.SetActive(false);

        Debug.LogError($"[WebGLBodyReplacer] ========== COMPLETED: {targetRoot.name} ==========");
        yield break;
    }

    // SWAP texture on material instance (affects only this character)
    private void SwapTextureOnMaterial(SkinnedMeshRenderer targetSmr, Texture newTexture)
    {
        if (targetSmr == null || newTexture == null) return;

        Debug.LogError($"[WebGLBodyReplacer] Swapping texture for: {targetSmr.gameObject.name}");

        if (cloneMaterialInsteadOfSwap)
        {
            // BACKUP MODE: Clone material
            Material[] originalMats = targetSmr.sharedMaterials;
            Material[] newMats = new Material[originalMats.Length];

            for (int i = 0; i < originalMats.Length; i++)
            {
                if (originalMats[i] == null) { newMats[i] = null; continue; }

                Material cloned = new Material(originalMats[i]);
                cloned.name = originalMats[i].name + "_Clone_" + targetSmr.gameObject.GetInstanceID();

                if (cloned.HasProperty("_BaseMap")) cloned.SetTexture("_BaseMap", newTexture);
                if (cloned.HasProperty("_MainTex")) cloned.SetTexture("_MainTex", newTexture);
                cloned.mainTexture = newTexture;

                newMats[i] = cloned;
                Debug.LogError($"[WebGLBodyReplacer] Material CLONED: {cloned.name}");
            }

            targetSmr.sharedMaterials = newMats;
        }
        else
        {
            // DEFAULT MODE: Swap texture on instance
            Material[] instanceMats = targetSmr.materials; // Creates unique instances

            for (int i = 0; i < instanceMats.Length; i++)
            {
                Material mat = instanceMats[i];
                if (mat == null) continue;

                bool set = false;
                string[] props = { "_BaseMap", "_MainTex", "_BaseColorTexture", "_AlbedoMap", "_Diffuse" };

                foreach (string prop in props)
                {
                    if (mat.HasProperty(prop))
                    {
                        mat.SetTexture(prop, newTexture);
                        set = true;
                        Debug.LogError($"[WebGLBodyReplacer] Texture set to: {prop}");
                    }
                }

                try { mat.mainTexture = newTexture; set = true; } catch { }

                if (set) Debug.LogError($"[WebGLBodyReplacer] ✓ Texture swapped on: {targetSmr.gameObject.name}");
            }

            targetSmr.materials = instanceMats;
        }
    }

    static List<string> BuildCandidateUrls(string baseUrl, string filename)
    {
        var list = new List<string>();
        if (!string.IsNullOrEmpty(baseUrl)) list.Add(baseUrl);

        var cid = ExtractCidFromIpfsUrl(baseUrl);
        if (!string.IsNullOrEmpty(cid))
        {
            list.Add($"https://ipfs.io/ipfs/{cid}/{filename}");
            list.Add($"https://cloudflare-ipfs.com/ipfs/{cid}/{filename}");
            list.Add($"https://dweb.link/ipfs/{cid}/{filename}");
            list.Add($"https://ipfs.io/ipfs/{cid}");
            list.Add($"https://{cid}.ipfs.dweb.link/{filename}");
        }
        return list.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
    }

    static string ExtractCidFromIpfsUrl(string url)
    {
        if (string.IsNullOrEmpty(url)) return null;
        try
        {
            var m = Regex.Match(url, @"/ipfs/([^/?#]+)", RegexOptions.IgnoreCase);
            if (m.Success) return m.Groups[1].Value;
        }
        catch { }
        return null;
    }

    static Transform FindChildByNameRecursive(Transform parent, string name)
    {
        if (parent == null || string.IsNullOrEmpty(name)) return null;
        if (string.Equals(parent.name, name, StringComparison.OrdinalIgnoreCase)) return parent;
        foreach (Transform child in parent)
        {
            var found = FindChildByNameRecursive(child, name);
            if (found != null) return found;
        }
        return null;
    }
}


/*

    public GameEntryPoint GameEntryPointObject;

    [Header("IPFS input")]
    public string baseIpfsUrl = "https://ipfs.io/ipfs/bafybeifina4x7lfbmykntgjqq7ntgjzlrtsj75yazihwxdtcucybgbptwe";
    public string knownFileName = "NewFoxy2.glb";
    public string bodyMaterialName;
    [Header("Target character")]
    public GameObject targetCharacter;


    [Header("Options")]
    public bool destroyImportedTemp = true;
    public bool verbose = true;
    public int requestTimeoutSeconds = 30;




    static readonly string[] gatewayPatterns = new string[]
     {
        "{0}",
        "https://ipfs.io/ipfs/{0}",
        "https://cloudflare-ipfs.com/ipfs/{0}",
        "https://dweb.link/ipfs/{0}",
        "https://gateway.pinata.cloud/ipfs/{0}",
        "https://{0}.ipfs.dweb.link/{1}"
     };

    public void StartReplaceForAssignedCharacter()
    {
        targetCharacter = GameEntryPointObject != null ? GameEntryPointObject.spawnedCharacter : targetCharacter;
        if (targetCharacter == null)
        {
            Debug.LogError("[ReplaceBodySafe] targetCharacter not assigned.");
            return;
        }
        StartCoroutine(DownloadImportAndAssignCoroutine(baseIpfsUrl, knownFileName, targetCharacter));
    }

    public void StartReplaceForCharacter(GameObject character)
    {
        if (character == null) { Debug.LogError("[ReplaceBodySafe] character null."); return; }
        StartCoroutine(DownloadImportAndAssignCoroutine(baseIpfsUrl, knownFileName, character));
    }

    private IEnumerator DownloadImportAndAssignCoroutine(string baseUrl, string filename, GameObject targetRoot)
    {
        if (string.IsNullOrEmpty(baseUrl)) { Debug.LogError("[ReplaceBodySafe] baseUrl empty."); yield break; }
        if (targetRoot == null) { Debug.LogError("[ReplaceBodySafe] targetRoot null."); yield break; }

        string cid = ExtractCidFromIpfsUrl(baseUrl);
        bool baseIsFullUrl = baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        List<string> candidates = new List<string>();
        if (baseIsFullUrl) candidates.Add(baseUrl);
        if (!string.IsNullOrEmpty(cid))
        {
            foreach (var p in gatewayPatterns)
            {
                if (p.Contains("{1}")) candidates.Add(string.Format(p, cid, filename));
                else candidates.Add(string.Format(p, cid));
            }
            if (!baseIsFullUrl && !string.IsNullOrEmpty(baseUrl)) candidates.Add(baseUrl.EndsWith("/") ? baseUrl + filename : baseUrl + "/" + filename);
        }
        else
        {
            candidates.Add(baseUrl);
            candidates.Add(baseUrl.EndsWith("/") ? baseUrl + filename : baseUrl + "/" + filename);
        }

        candidates = candidates.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();

        if (verbose)
        {
            Debug.Log("[ReplaceBodySafe] Candidate URLs to try:");
            foreach (var c in candidates) Debug.Log("  " + c);
        }

        byte[] glbBytes = null;
        string usedUrl = null;

        foreach (var url in candidates)
        {
            if (string.IsNullOrEmpty(url)) continue;
            if (verbose) Debug.Log("[ReplaceBodySafe] Probing: " + url);

            // HEAD probe (no try/catch around yields)
            UnityWebRequest headReq = UnityWebRequest.Head(url);
            headReq.timeout = 8;
            var headOp = headReq.SendWebRequest();
            while (!headOp.isDone) yield return null;
#if UNITY_2020_1_OR_NEWER
            bool headOk = headReq.result == UnityWebRequest.Result.Success;
#else
            bool headOk = !headReq.isNetworkError && !headReq.isHttpError;
#endif
            if (verbose) Debug.Log($"[ReplaceBodySafe] HEAD success={headOk} for {url} ; Access-Control-Allow-Origin={headReq.GetResponseHeader("Access-Control-Allow-Origin")}");
            headReq.Dispose();

            // GET request (no try/catch around yields)
            UnityWebRequest uwr = UnityWebRequest.Get(url);
            uwr.downloadHandler = new DownloadHandlerBuffer();
            uwr.timeout = requestTimeoutSeconds;
            var op = uwr.SendWebRequest();
            while (!op.isDone) yield return null;

#if UNITY_2020_1_OR_NEWER
            bool failed = uwr.result != UnityWebRequest.Result.Success;
#else
            bool failed = uwr.isNetworkError || uwr.isHttpError;
#endif
            if (failed)
            {
                string resp = uwr.responseCode != 0 ? uwr.responseCode.ToString() : "no-http-code";
                Debug.LogWarning($"[ReplaceBodySafe] GET failed: {uwr.error} (resp {resp}) url={url}");
                if (Application.platform == RuntimePlatform.WebGLPlayer && uwr.responseCode == 0)
                {
                    Debug.LogWarning("[ReplaceBodySafe] Response code 0 on WebGL. Likely a CORS or mixed-content issue. Try a different gateway or host your page on HTTPS.");
                }
                uwr.Dispose();
                continue;
            }

            var data = uwr.downloadHandler.data;
            var ct = (uwr.GetResponseHeader("Content-Type") ?? "").ToLowerInvariant();
            string allowHeader = (uwr.GetResponseHeader("Access-Control-Allow-Origin") ?? "").ToLowerInvariant();

            if (verbose) Debug.Log($"[ReplaceBodySafe] GET succeeded. Content-Type={ct} AllowOrigin={allowHeader}  bytes={data?.Length ?? 0}");

            if (data != null && data.Length >= 4 &&
                data[0] == (byte)'g' && data[1] == (byte)'l' && data[2] == (byte)'T' && data[3] == (byte)'F')
            {
                bool isDraco = GLBContainsDracoExtension(data);
                if (isDraco)
                {
                    Debug.LogError($"[ReplaceBodySafe] Downloaded GLB from {url} is Draco-compressed (KHR_draco_mesh_compression). Cannot decode on WebGL without Draco WASM.");
                    uwr.Dispose();
                    continue;
                }

                if (Application.platform == RuntimePlatform.WebGLPlayer && string.IsNullOrEmpty(allowHeader))
                {
                    Debug.LogWarning($"[ReplaceBodySafe] Gateway {url} did not include Access-Control-Allow-Origin header. It may still work, but if you get responseCode=0 or CORS errors try a different gateway.");
                }

                // success candidate
                glbBytes = data;
                usedUrl = url;
                uwr.Dispose();
                break;
            }

            // If content-type indicates binary but magic not found, warn and skip
            if (!string.IsNullOrEmpty(ct) && (ct.Contains("application/octet-stream") || ct.Contains("model/gltf-binary")))
            {
                Debug.LogWarning("[ReplaceBodySafe] Content-type indicates binary but GLB magic header not found. Skipping candidate: " + url);
                uwr.Dispose();
                continue;
            }

            // parse potential directory listing
            string bodyText = null;
            try { bodyText = uwr.downloadHandler.text; } catch { bodyText = null; }
            if (!string.IsNullOrEmpty(bodyText) && (ct.Contains("html") || bodyText.Contains("<a ")))
            {
                var parsed = FindFirstGltfOrGlbLinkInHtml(bodyText, url);
                if (!string.IsNullOrEmpty(parsed))
                {
                    if (verbose) Debug.Log("[ReplaceBodySafe] Found model link in directory listing: " + parsed);
                    // insert at front so next loop iteration tries it first
                    candidates.Insert(0, parsed);
                }
            }

            uwr.Dispose();
        } // foreach candidates

        if (glbBytes == null)
        {
            Debug.LogError("[ReplaceBodySafe] Could not download a suitable (non-Draco) GLB from any gateway. Problems to check:\n - Is the GLB Draco-compressed?\n - Are gateways reachable and returning CORS headers?\n - Is your page served via HTTPS while gateway is HTTPS (no mixed-content)?");
            yield break;
        }

        if (verbose) Debug.Log("[ReplaceBodySafe] Proceeding to import GLB from: " + usedUrl);

        // Import (these are non-yielding operations; ok to try/catch)
        ImportSettings settings = new ImportSettings();
        GameObject importedRoot = null;

        try
        {
            importedRoot = Importer.LoadFromBytes(glbBytes, settings);
            if (importedRoot != null)
            {
                if (verbose) Debug.Log("[ReplaceBodySafe] Importer.LoadFromBytes succeeded.");
            }
            else
            {
                Debug.LogWarning("[ReplaceBodySafe] Importer.LoadFromBytes returned null. Trying fallback to writing file + LoadFromFile.");
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[ReplaceBodySafe] Importer.LoadFromBytes threw: " + ex.Message);
            importedRoot = null;
        }

        if (importedRoot == null)
        {
            string tempDir = Application.temporaryCachePath;
            if (string.IsNullOrEmpty(tempDir)) tempDir = Application.persistentDataPath;
            try
            {
                if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);
                string tmpPath = Path.Combine(tempDir, filename);
                File.WriteAllBytes(tmpPath, glbBytes);
                if (verbose) Debug.Log("[ReplaceBodySafe] Wrote GLB to temp file: " + tmpPath);

                try
                {
                    importedRoot = Importer.LoadFromFile(tmpPath, settings);
                    if (importedRoot != null)
                    {
                        if (verbose) Debug.Log("[ReplaceBodySafe] Importer.LoadFromFile succeeded.");
                    }
                    else
                    {
                        Debug.LogWarning("[ReplaceBodySafe] Importer.LoadFromFile returned null.");
                    }
                }
                catch (Exception exf)
                {
                    Debug.LogWarning("[ReplaceBodySafe] Importer.LoadFromFile threw: " + exf.Message);
                }
            }
            catch (Exception fileEx)
            {
                Debug.LogWarning("[ReplaceBodySafe] Failed writing temp file for fallback: " + fileEx.Message);
            }
        }

        if (importedRoot == null)
        {
            Debug.LogError("[ReplaceBodySafe] Failed to import GLB on this platform. Check console for details: CORS, Draco compression, or GLTFUtility support.");
            yield break;
        }

        importedRoot.name = "Imported_TempRoot";

        try
        {
            AssignImportedToTarget(importedRoot, targetRoot);
        }
        catch (Exception ex)
        {
            Debug.LogError("[ReplaceBodySafe] Exception during assignment: " + ex);
        }

        if (destroyImportedTemp) Destroy(importedRoot);
        else importedRoot.SetActive(false);

        yield break;
    }

    // ---------- Assignment logic (same as before) ----------
    private void AssignImportedToTarget(GameObject importedRoot, GameObject targetRoot)
    {
        var importedSmr = importedRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
        Mesh importedMesh = null;
        bool importedHasSkin = false;
        Transform[] importedBones = null;
        Transform importedRootBone = null;
        Material[] importedMaterials = null;

        if (importedSmr != null)
        {
            importedMesh = importedSmr.sharedMesh;
            importedHasSkin = (importedMesh != null && importedMesh.bindposes != null && importedMesh.bindposes.Length > 0);
            importedBones = importedSmr.bones;
            importedRootBone = importedSmr.rootBone;
            importedMaterials = importedSmr.sharedMaterials;
            if (verbose) Debug.Log("[ReplaceBodySafe] Imported SkinnedMeshRenderer found: " + importedSmr.name + " hasSkin=" + importedHasSkin);
        }
        else
        {
            var mf = importedRoot.GetComponentInChildren<MeshFilter>(true);
            var mr = importedRoot.GetComponentInChildren<MeshRenderer>(true);
            if (mf != null && mf.sharedMesh != null)
            {
                importedMesh = mf.sharedMesh;
                importedHasSkin = false;
                importedMaterials = mr != null ? mr.sharedMaterials : null;
                if (verbose) Debug.Log("[ReplaceBodySafe] Imported MeshFilter found: " + mf.name);
            }
            else
            {
                Debug.LogError("[ReplaceBodySafe] No mesh found in imported GLB.");
                return;
            }
        }

        if (importedMesh == null)
        {
            Debug.LogError("[ReplaceBodySafe] importedMesh null.");
            return;
        }

        var bodyT = FindChildByNameRecursive(targetRoot.transform, "body");
        if (bodyT == null) { Debug.LogError("[ReplaceBodySafe] Could not find child named 'body' under targetCharacter."); return; }
        var targetSmr = bodyT.GetComponent<SkinnedMeshRenderer>();
        if (targetSmr == null) { Debug.LogError("[ReplaceBodySafe] Target 'body' does not have a SkinnedMeshRenderer."); return; }
        Mesh targetMesh = targetSmr.sharedMesh;
        if (targetMesh == null) { Debug.LogError("[ReplaceBodySafe] Target SMR has no mesh assigned."); return; }

        if (importedHasSkin)
        {
            var targetTransforms = targetRoot.GetComponentsInChildren<Transform>(true);
            var nameToTarget = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in targetTransforms) if (!nameToTarget.ContainsKey(t.name)) nameToTarget.Add(t.name, t);

            Transform[] mappedBones = new Transform[importedBones != null ? importedBones.Length : 0];
            List<string> missing = new List<string>();
            if (importedBones != null)
            {
                for (int i = 0; i < importedBones.Length; i++)
                {
                    var sb = importedBones[i];
                    if (sb == null) { mappedBones[i] = null; continue; }
                    if (nameToTarget.TryGetValue(sb.name, out var mapped)) mappedBones[i] = mapped;
                    else { mappedBones[i] = null; missing.Add(sb.name); }
                }
            }

            if (missing.Count > 0) Debug.LogWarning("[ReplaceBodySafe] imported skinned mesh: missing bones on target: " + string.Join(", ", missing.Take(15)));

            targetSmr.sharedMesh = importedMesh;
            ApplyImportedMaterialToTarget(importedMaterials, targetSmr);

            if (mappedBones != null && mappedBones.Length > 0) targetSmr.bones = mappedBones;

            if (importedRootBone != null && nameToTarget.TryGetValue(importedRootBone.name, out var mappedRoot)) targetSmr.rootBone = mappedRoot;
            else { foreach (var b in targetSmr.bones) { if (b != null) { targetSmr.rootBone = b; break; } } }

            if (verbose) Debug.Log("[ReplaceBodySafe] Assigned imported skinned mesh to target SMR. Animations should work.");
            return;
        }

        // unskinned -> vertex-replacement if topology matches
        Transform importedMeshTransform = (importedSmr != null) ? importedSmr.transform : importedRoot.GetComponentInChildren<MeshFilter>(true).transform;
        UnityEngine.Matrix4x4 M = targetSmr.transform.worldToLocalMatrix * importedMeshTransform.localToWorldMatrix;
        UnityEngine.Matrix4x4 invTransposeM = M.inverse.transpose;

        UnityEngine.Vector3[] importVerts = importedMesh.vertices;
        UnityEngine.Vector3[] importNormals = importedMesh.normals;
        UnityEngine.Vector4[] importTangents = importedMesh.tangents;

        if (importVerts == null) { Debug.LogError("[ReplaceBodySafe] imported mesh vertices null."); return; }

        if (importVerts.Length != targetMesh.vertexCount)
        {
            Debug.LogError($"[ReplaceBodySafe] Vertex count mismatch: imported={importVerts.Length}, target={targetMesh.vertexCount}. Cannot reuse boneWeights.");
            return;
        }

        UnityEngine.Vector3[] newVerts = new UnityEngine.Vector3[importVerts.Length];
        for (int i = 0; i < importVerts.Length; i++) newVerts[i] = M.MultiplyPoint3x4(importVerts[i]);

        UnityEngine.Vector3[] newNormals = null;
        if (importNormals != null && importNormals.Length == importVerts.Length)
        {
            newNormals = new UnityEngine.Vector3[importNormals.Length];
            for (int i = 0; i < importNormals.Length; i++) newNormals[i] = (invTransposeM.MultiplyVector(importNormals[i])).normalized;
        }

        UnityEngine.Vector4[] newTangents = null;
        if (importTangents != null && importTangents.Length == importVerts.Length)
        {
            newTangents = new UnityEngine.Vector4[importTangents.Length];
            for (int i = 0; i < importTangents.Length; i++)
            {
                var t = new UnityEngine.Vector3(importTangents[i].x, importTangents[i].y, importTangents[i].z);
                var tt = invTransposeM.MultiplyVector(t).normalized;
                newTangents[i] = new UnityEngine.Vector4(tt.x, tt.y, tt.z, importTangents[i].w);
            }
        }

        Mesh newMesh = Instantiate(targetMesh);
        newMesh.name = targetMesh.name + "_replacedVertices";

        newMesh.vertices = newVerts;
        if (newNormals != null) newMesh.normals = newNormals; else newMesh.RecalculateNormals();
        if (newTangents != null) newMesh.tangents = newTangents; else { try { newMesh.RecalculateTangents(); } catch { } }

        var targetBindposes = targetMesh.bindposes;
        var targetBoneWeights = targetMesh.boneWeights;
        if (targetBindposes != null && targetBindposes.Length > 0 && targetBoneWeights != null && targetBoneWeights.Length == newMesh.vertexCount)
        {
            newMesh.bindposes = targetBindposes;
            newMesh.boneWeights = targetBoneWeights;
        }
        else
        {
            Debug.LogWarning("[ReplaceBodySafe] Target mesh has no bindposes or boneWeights mismatch. Animations may not work.");
        }

        newMesh.RecalculateBounds();
        newMesh.UploadMeshData(false);

        ApplyImportedMaterialToTarget(importedMaterials, targetSmr);

        targetSmr.sharedMesh = newMesh;

        if (verbose) Debug.Log("[ReplaceBodySafe] Vertex-replacement successful. Animations should behave as before (if topology matches).");
    }

    private void ApplyImportedMaterialToTarget(Material[] importedMaterials, SkinnedMeshRenderer targetSmr)
    {
        if (importedMaterials == null || importedMaterials.Length == 0)
        {
            if (verbose) Debug.Log("[ReplaceBodySafe] No materials found in imported GLB to apply.");
            return;
        }

        Material bodyMat = importedMaterials.FirstOrDefault(m => m != null && string.Equals(m.name, bodyMaterialName, StringComparison.OrdinalIgnoreCase));
        int targetSlots = targetSmr.sharedMaterials != null && targetSmr.sharedMaterials.Length > 0
            ? targetSmr.sharedMaterials.Length
            : Mathf.Max(1, targetSmr.sharedMesh != null ? targetSmr.sharedMesh.subMeshCount : 1);

        if (bodyMat != null)
        {
            Material[] newMats = new Material[targetSlots];
            for (int i = 0; i < targetSlots; i++) newMats[i] = bodyMat;
            targetSmr.sharedMaterials = newMats;
            if (verbose) Debug.Log("[ReplaceBodySafe] Applied material '" + bodyMaterialName + "' to target SMR (all slots).");
            return;
        }

        if (importedMaterials.Length == targetSlots)
        {
            targetSmr.sharedMaterials = importedMaterials;
            if (verbose) Debug.Log("[ReplaceBodySafe] Applied imported materials to target SMR (matching slot count).");
            return;
        }

        Material[] fallback = new Material[targetSlots];
        for (int i = 0; i < targetSlots; i++)
        {
            fallback[i] = importedMaterials[Math.Min(i, importedMaterials.Length - 1)];
            if (fallback[i] == null && importedMaterials.Length > 0) fallback[i] = importedMaterials[0];
        }
        targetSmr.sharedMaterials = fallback;
        if (verbose) Debug.Log("[ReplaceBodySafe] Applied imported materials to target SMR using fallback fill.");
    }

    static string ExtractCidFromIpfsUrl(string url)
    {
        if (string.IsNullOrEmpty(url)) return null;
        try
        {
            var m = Regex.Match(url, @"/ipfs/([^/?#]+)", RegexOptions.IgnoreCase);
            if (m.Success) return m.Groups[1].Value;
            if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase) && url.Length > 8) return url.Trim();
        }
        catch { }
        return null;
    }

    static string ToAbsoluteIpfsUrl(string urlOrPath, string baseUrl)
    {
        if (string.IsNullOrEmpty(urlOrPath)) return null;
        urlOrPath = urlOrPath.Trim();
        if (urlOrPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || urlOrPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return urlOrPath;
        if (urlOrPath.StartsWith("/ipfs/", StringComparison.OrdinalIgnoreCase))
            return "https://ipfs.io" + urlOrPath;
        if (!string.IsNullOrEmpty(baseUrl))
        {
            if (baseUrl.EndsWith("/")) return baseUrl + urlOrPath.TrimStart('/');
            else return baseUrl + "/" + urlOrPath.TrimStart('/');
        }
        return "https://ipfs.io/ipfs/" + urlOrPath;
    }

    static string FindFirstGltfOrGlbLinkInHtml(string html, string baseUrl)
    {
        if (string.IsNullOrEmpty(html)) return null;
        var href = new Regex(@"href\s*=\s*['""](?<url>[^'""]+?\.(glb|gltf)(?:\?[^'""]*)?)['""]", RegexOptions.IgnoreCase);
        var m = href.Match(html);
        if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
        var src = new Regex(@"src\s*=\s*['""](?<url>[^'""]+?\.(glb|gltf)(?:\?[^'""]*)?)['""]", RegexOptions.IgnoreCase);
        m = src.Match(html);
        if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
        var ipfs = new Regex(@"(?<url>/ipfs/[^'""\s>]+?\.(glb|gltf))", RegexOptions.IgnoreCase);
        m = ipfs.Match(html);
        if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
        return null;
    }

    // Detect KHR_draco_mesh_compression by reading GLB JSON chunk and searching for the extension string
    static bool GLBContainsDracoExtension(byte[] glb)
    {
        try
        {
            if (glb == null || glb.Length < 20) return false;
            Func<int, uint> readUint = (off) =>
            {
                return (uint)(glb[off] | (glb[off + 1] << 8) | (glb[off + 2] << 16) | (glb[off + 3] << 24));
            };
            uint chunk0Len = readUint(12);
            uint chunk0Type = readUint(16);
            if (chunk0Type != 0x4E4F534A) return false;
            int jsonStart = 20;
            int jsonLen = (int)chunk0Len;
            if (jsonStart + jsonLen > glb.Length) jsonLen = glb.Length - jsonStart;
            string json = Encoding.UTF8.GetString(glb, jsonStart, jsonLen);
            if (json.IndexOf("KHR_draco_mesh_compression", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }
        catch
        {
            return false;
        }
    }

    static Transform FindChildByNameRecursive(Transform parent, string name)
    {
        if (parent == null || string.IsNullOrEmpty(name)) return null;
        if (string.Equals(parent.name, name, StringComparison.OrdinalIgnoreCase)) return parent;
        foreach (Transform child in parent)
        {
            var found = FindChildByNameRecursive(child, name);
            if (found != null) return found;
        }
        return null;
    }
}



*/









// Public entrypoint for UI buttons
/*public void StartReplaceForAssignedCharacter()
{
    targetCharacter = GameEntryPointObject != null ? GameEntryPointObject.spawnedCharacter : targetCharacter;

    if (targetCharacter == null)
    {
        Debug.LogError("[ReplaceBodyAuto] targetCharacter not assigned.");
        return;
    }
    StartCoroutine(DownloadImportAndAssignCoroutine(baseIpfsUrl, knownFileName, targetCharacter));
}

public void StartReplaceForCharacter(GameObject character)
{
    if (character == null) { Debug.LogError("[ReplaceBodyAuto] character null."); return; }
    StartCoroutine(DownloadImportAndAssignCoroutine(baseIpfsUrl, knownFileName, character));
}

private IEnumerator DownloadImportAndAssignCoroutine(string baseUrl, string filename, GameObject targetRoot)
{
    if (string.IsNullOrEmpty(baseUrl)) { Debug.LogError("[ReplaceBodyAuto] baseUrl empty."); yield break; }
    if (targetRoot == null) { Debug.LogError("[ReplaceBodyAuto] targetRoot null."); yield break; }

    // --- download GLB bytes robustly ---
    var candidates = BuildCandidateUrls(baseUrl, filename);
    byte[] glbBytes = null;
    string usedUrl = null;

    foreach (var url in candidates)
    {
        if (string.IsNullOrWhiteSpace(url)) continue;
        if (verbose) Debug.Log("[ReplaceBodyAuto] Trying: " + url);

        using (var uwr = UnityWebRequest.Get(url))
        {
            uwr.timeout = requestTimeoutSeconds;
            yield return uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (uwr.result != UnityWebRequest.Result.Success)
#else
            if (uwr.isNetworkError || uwr.isHttpError)
#endif
            {
                if (verbose) Debug.Log("[ReplaceBodyAuto] GET failed: " + uwr.error);
                continue;
            }

            var data = uwr.downloadHandler.data;
            var ct = (uwr.GetResponseHeader("Content-Type") ?? "").ToLowerInvariant();

            // detect GLB magic header
            if (data != null && data.Length >= 4 &&
                data[0] == (byte)'g' && data[1] == (byte)'l' && data[2] == (byte)'T' && data[3] == (byte)'F')
            {
                glbBytes = data;
                usedUrl = url;
                if (verbose) Debug.Log("[ReplaceBodyAuto] GLB header found at: " + url);
                break;
            }

            if (ct.Contains("application/octet-stream") || ct.Contains("model/gltf-binary") || ct.Contains("model/gltf+json"))
            {
                glbBytes = data;
                usedUrl = url;
                if (verbose) Debug.Log("[ReplaceBodyAuto] Binary response at: " + url);
                break;
            }

            // parse directory listing for .glb link
            string bodyText = uwr.downloadHandler.text;
            if (!string.IsNullOrEmpty(bodyText) && (ct.Contains("html") || bodyText.Contains("<a ")))
            {
                var parsed = FindFirstGltfOrGlbLinkInHtml(bodyText, url);
                if (!string.IsNullOrEmpty(parsed))
                {
                    if (verbose) Debug.Log("[ReplaceBodyAuto] Found model link in listing: " + parsed);
                    using (var uwr2 = UnityWebRequest.Get(parsed))
                    {
                        uwr2.timeout = requestTimeoutSeconds;
                        yield return uwr2.SendWebRequest();
#if UNITY_2020_1_OR_NEWER
                        if (uwr2.result == UnityWebRequest.Result.Success)
#else
                        if (!uwr2.isNetworkError && !uwr2.isHttpError)
#endif
                        {
                            var d2 = uwr2.downloadHandler.data;
                            if (d2 != null && d2.Length >= 4 &&
                                d2[0] == (byte)'g' && d2[1] == (byte)'l' && d2[2] == (byte)'T' && d2[3] == (byte)'F')
                            {
                                glbBytes = d2;
                                usedUrl = parsed;
                                if (verbose) Debug.Log("[ReplaceBodyAuto] Downloaded GLB from parsed link: " + parsed);
                                break;
                            }
                        }
                        else if (verbose) Debug.Log("[ReplaceBodyAuto] parsed link GET failed: " + uwr2.error);
                    }
                }
            }
        }
    }

    if (glbBytes == null || glbBytes.Length == 0)
    {
        Debug.LogError("[ReplaceBodyAuto] Could not download GLB bytes from any candidate URL.");
        yield break;
    }
    if (verbose) Debug.Log("[ReplaceBodyAuto] Using GLB URL: " + (usedUrl ?? "unknown") + "  bytes=" + glbBytes.Length);

    // --- import via GLTFUtility ---
    GameObject importedRoot = null;
    try
    {
        var settings = new ImportSettings();
        importedRoot = Importer.LoadFromBytes(glbBytes, settings);
        if (importedRoot == null)
        {
            Debug.LogError("[ReplaceBodyAuto] Importer.LoadFromBytes returned null.");
            yield break;
        }
    }
    catch (Exception ex)
    {
        Debug.LogError("[ReplaceBodyAuto] Exception while importing GLB: " + ex);
        yield break;
    }
    importedRoot.name = "Imported_TempRoot";

    // --- find imported mesh (prefer SkinnedMeshRenderer, else MeshFilter) ---
    var importedSmr = importedRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
    Mesh importedMesh = null;
    bool importedHasSkin = false;
    Transform[] importedBones = null;
    Transform importedRootBone = null;
    Material[] importedMaterials = null;

    if (importedSmr != null)
    {
        importedMesh = importedSmr.sharedMesh;
        importedHasSkin = (importedMesh != null && importedMesh.bindposes != null && importedMesh.bindposes.Length > 0);
        importedBones = importedSmr.bones;
        importedRootBone = importedSmr.rootBone;
        importedMaterials = importedSmr.sharedMaterials;
        if (verbose) Debug.Log("[ReplaceBodyAuto] Imported SkinnedMeshRenderer found: " + importedSmr.name + " | hasSkin=" + importedHasSkin);
    }
    else
    {
        var mf = importedRoot.GetComponentInChildren<MeshFilter>(true);
        var mr = importedRoot.GetComponentInChildren<MeshRenderer>(true);
        if (mf != null && mf.sharedMesh != null)
        {
            importedMesh = mf.sharedMesh;
            importedHasSkin = false;
            importedMaterials = mr != null ? mr.sharedMaterials : null;
            if (verbose) Debug.Log("[ReplaceBodyAuto] Imported static MeshFilter found: " + mf.name);
        }
        else
        {
            Debug.LogError("[ReplaceBodyAuto] No mesh found in imported GLB.");
            if (destroyImportedTemp) Destroy(importedRoot);
            yield break;
        }
    }

    if (importedMesh == null)
    {
        Debug.LogError("[ReplaceBodyAuto] importedMesh null.");
        if (destroyImportedTemp) Destroy(importedRoot);
        yield break;
    }

    // --- find target body SkinnedMeshRenderer ---
    var bodyT = FindChildByNameRecursive(targetRoot.transform, "body");
    if (bodyT == null)
    {
        Debug.LogError("[ReplaceBodyAuto] Could not find child named 'body' under targetCharacter.");
        if (destroyImportedTemp) Destroy(importedRoot);
        yield break;
    }

    var targetSmr = bodyT.GetComponent<SkinnedMeshRenderer>();
    if (targetSmr == null)
    {
        Debug.LogError("[ReplaceBodyAuto] Target 'body' does not have a SkinnedMeshRenderer.");
        if (destroyImportedTemp) Destroy(importedRoot);
        yield break;
    }

    Mesh targetMesh = targetSmr.sharedMesh;
    if (targetMesh == null)
    {
        Debug.LogError("[ReplaceBodyAuto] Target SMR has no mesh assigned.");
        if (destroyImportedTemp) Destroy(importedRoot);
        yield break;
    }

    // If imported is already skinned and bone names match, we can assign similarly to earlier code:
    if (importedHasSkin)
    {
        // Map imported bones to target bones by name (name-based)
        var targetTransforms = targetRoot.GetComponentsInChildren<Transform>(true);
        var nameToTarget = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
        foreach (var t in targetTransforms) if (!nameToTarget.ContainsKey(t.name)) nameToTarget.Add(t.name, t);

        Transform[] mappedBones = new Transform[importedBones != null ? importedBones.Length : 0];
        List<string> missing = new List<string>();
        if (importedBones != null)
        {
            for (int i = 0; i < importedBones.Length; i++)
            {
                var sb = importedBones[i];
                if (sb == null) { mappedBones[i] = null; continue; }
                if (nameToTarget.TryGetValue(sb.name, out var mapped)) mappedBones[i] = mapped;
                else { mappedBones[i] = null; missing.Add(sb.name); }
            }
        }

        if (missing.Count > 0) Debug.LogWarning("[ReplaceBodyAuto] imported skinned mesh: missing bones on target: " + string.Join(", ", missing.Take(15)));

        // assign imported mesh (possibly scaled earlier elsewhere)
        targetSmr.sharedMesh = importedMesh;

        // --- MATERIAL HANDLING: SKINNED CASE ---
        ApplyImportedMaterialToTarget(importedMaterials, targetSmr);

        if (mappedBones != null && mappedBones.Length > 0) targetSmr.bones = mappedBones;

        // map root bone
        if (importedRootBone != null && nameToTarget.TryGetValue(importedRootBone.name, out var mappedRoot)) targetSmr.rootBone = mappedRoot;
        else
        {
            foreach (var b in targetSmr.bones) { if (b != null) { targetSmr.rootBone = b; break; } }
        }

        if (destroyImportedTemp) Destroy(importedRoot);
        if (verbose) Debug.Log("[ReplaceBodyAuto] Assigned imported skinned mesh to target SMR. Animations should work.");
        yield break;
    }

    // -----------------------------
    // At this point: importedMesh is UN-SKINNED (typical when you exported mesh only).
    // We will attempt to reuse the target's boneWeights & bindposes and only replace vertices/normals/tangents.
    // This requires that the imported mesh and target mesh have the same vertex count AND the same vertex ordering.
    // -----------------------------
    if (verbose) Debug.Log("[ReplaceBodyAuto] Imported mesh is UN-SKINNED. Attempting vertex-replacement using target boneWeights & bindposes.");

    // Get arrays from imported mesh (transform them into target SMR local space)
    // Compute transform M: P_targetLocal = M * P_importLocal
    // M = target.worldToLocal * importedRootOrMeshLocalToWorld
    // Use the transform of the imported mesh root (prefer the MeshFilter/SMR transform)
    Transform importedMeshTransform = (importedSmr != null) ? importedSmr.transform : importedRoot.GetComponentInChildren<MeshFilter>(true).transform;
    UnityEngine.Matrix4x4 M = targetSmr.transform.worldToLocalMatrix * importedMeshTransform.localToWorldMatrix;
    UnityEngine.Matrix4x4 invTransposeM = M.inverse.transpose;

    UnityEngine.Vector3[] importVerts = importedMesh.vertices;
    UnityEngine.Vector3[] importNormals = importedMesh.normals;
    UnityEngine.Vector4[] importTangents = importedMesh.tangents;

    if (importVerts == null)
    {
        Debug.LogError("[ReplaceBodyAuto] imported mesh vertices null.");
        if (destroyImportedTemp) Destroy(importedRoot);
        yield break;
    }

    // Check vertex count compatibility
    if (importVerts.Length != targetMesh.vertexCount)
    {
        Debug.LogError($"[ReplaceBodyAuto] Vertex count mismatch: imported={importVerts.Length}, target={targetMesh.vertexCount}. Cannot reuse boneWeights. You must export a skinned mesh (with weights) or ensure identical topology/order.");
        if (destroyImportedTemp) Destroy(importedRoot);
        yield break;
    }

    // Transform imported verts/normals/tangents into target local space
    UnityEngine.Vector3[] newVerts = new UnityEngine.Vector3[importVerts.Length];
    for (int i = 0; i < importVerts.Length; i++) newVerts[i] = M.MultiplyPoint3x4(importVerts[i]);

    UnityEngine.Vector3[] newNormals = null;
    if (importNormals != null && importNormals.Length == importVerts.Length)
    {
        newNormals = new UnityEngine.Vector3[importNormals.Length];
        for (int i = 0; i < importNormals.Length; i++) newNormals[i] = (invTransposeM.MultiplyVector(importNormals[i])).normalized;
    }

    UnityEngine.Vector4[] newTangents = null;
    if (importTangents != null && importTangents.Length == importVerts.Length)
    {
        newTangents = new UnityEngine.Vector4[importTangents.Length];
        for (int i = 0; i < importTangents.Length; i++)
        {
            var t = new UnityEngine.Vector3(importTangents[i].x, importTangents[i].y, importTangents[i].z);
            var tt = invTransposeM.MultiplyVector(t).normalized;
            newTangents[i] = new UnityEngine.Vector4(tt.x, tt.y, tt.z, importTangents[i].w);
        }
    }

    // Create a copy of the target mesh and replace geometry arrays, keeping boneWeights & bindposes from the target mesh
    Mesh newMesh = Instantiate(targetMesh);
    newMesh.name = targetMesh.name + "_replacedVertices";

    // assign vertices/normals/tangents
    newMesh.vertices = newVerts;
    if (newNormals != null) newMesh.normals = newNormals; else newMesh.RecalculateNormals();
    if (newTangents != null) newMesh.tangents = newTangents; else { try { newMesh.RecalculateTangents(); } catch { } }

    // keep boneWeights and bindposes from the target mesh (these are crucial for animation)
    var targetBindposes = targetMesh.bindposes;
    var targetBoneWeights = targetMesh.boneWeights;
    if (targetBindposes != null && targetBindposes.Length > 0 && targetBoneWeights != null && targetBoneWeights.Length == newMesh.vertexCount)
    {
        newMesh.bindposes = targetBindposes;
        newMesh.boneWeights = targetBoneWeights;
    }
    else
    {
        Debug.LogWarning("[ReplaceBodyAuto] Target mesh has no bindposes or boneWeights mismatch. Animations may not work.");
    }

    newMesh.RecalculateBounds();
    newMesh.UploadMeshData(false);

    // --- MATERIAL HANDLING: UN-SKINNED CASE (apply imported material if available) ---
    ApplyImportedMaterialToTarget(importedMaterials, targetSmr);

    // Finally assign the new mesh to the target SkinnedMeshRenderer (keeps bones + animator intact)
    targetSmr.sharedMesh = newMesh;

    if (verbose) Debug.Log("[ReplaceBodyAuto] Vertex-replacement successful. Animations should behave as before (if topology matches).");

    // cleanup
    if (destroyImportedTemp) Destroy(importedRoot);
    else importedRoot.SetActive(false);

    yield break;
}

// ---------- MATERIAL UTILITY ----------
private void ApplyImportedMaterialToTarget(Material[] importedMaterials, SkinnedMeshRenderer targetSmr)
{
    if (importedMaterials == null || importedMaterials.Length == 0)
    {
        if (verbose) Debug.Log("[ReplaceBodyAuto] No materials found in imported GLB to apply.");
        return;
    }

    // Try find "BodyMaterial" by name (case-insensitive)
    Material bodyMat = importedMaterials.FirstOrDefault(m => m != null && string.Equals(m.name, bodyMaterialName, StringComparison.OrdinalIgnoreCase));

    int targetSlots = targetSmr.sharedMaterials != null && targetSmr.sharedMaterials.Length > 0 ? targetSmr.sharedMaterials.Length : Mathf.Max(1, targetSmr.sharedMesh != null ? targetSmr.sharedMesh.subMeshCount : 1);

    if (bodyMat != null)
    {
        // Replace all material slots with BodyMaterial (user wanted full replacement)
        Material[] newMats = new Material[targetSlots];
        for (int i = 0; i < targetSlots; i++) newMats[i] = bodyMat;
        targetSmr.sharedMaterials = newMats;
        if (verbose) Debug.Log("[ReplaceBodyAuto] Applied material 'bodyMaterialName' to target SMR (all slots).");
        return;
    }

    // Fallback: imported doesn't have "BodyMaterial", but has materials. Try to apply them sensibly.
    // If imported materials length matches target slot count, assign directly.
    if (importedMaterials.Length == targetSlots)
    {
        targetSmr.sharedMaterials = importedMaterials;
        if (verbose) Debug.Log("[ReplaceBodyAuto] Applied imported materials to target SMR (matching slot count).");
        return;
    }

    // Otherwise create a new array sized to target slots and fill from imported materials (looping if necessary)
    Material[] fallback = new Material[targetSlots];
    for (int i = 0; i < targetSlots; i++)
    {
        fallback[i] = importedMaterials[Math.Min(i, importedMaterials.Length - 1)];
        if (fallback[i] == null && importedMaterials.Length > 0) fallback[i] = importedMaterials[0];
    }
    targetSmr.sharedMaterials = fallback;
    if (verbose) Debug.Log("[ReplaceBodyAuto] Applied imported materials to target SMR using fallback fill.");
}

// ---------- helpers ----------
static List<string> BuildCandidateUrls(string baseUrl, string filename)
{
    var list = new List<string>();
    if (!string.IsNullOrEmpty(baseUrl)) list.Add(baseUrl);
    if (!string.IsNullOrEmpty(filename))
    {
        if (baseUrl.EndsWith("/")) list.Add(baseUrl + filename);
        else list.Add(baseUrl + "/" + filename);
    }
    var cid = ExtractCidFromIpfsUrl(baseUrl);
    if (!string.IsNullOrEmpty(cid))
    {
        list.Add($"https://ipfs.io/ipfs/{cid}/{filename}");
        list.Add($"https://cloudflare-ipfs.com/ipfs/{cid}/{filename}");
        list.Add($"https://dweb.link/ipfs/{cid}/{filename}");
        list.Add($"https://gateway.pinata.cloud/ipfs/{cid}/{filename}");
        list.Add($"https://ipfs.io/ipfs/{cid}");
        list.Add($"https://cloudflare-ipfs.com/ipfs/{cid}");
        list.Add($"https://{cid}.ipfs.dweb.link/{filename}");
    }
    return list;
}

static string ExtractCidFromIpfsUrl(string url)
{
    if (string.IsNullOrEmpty(url)) return null;
    try
    {
        var m = Regex.Match(url, @"/ipfs/([^/?#]+)", RegexOptions.IgnoreCase);
        if (m.Success) return m.Groups[1].Value;
        var u = new Uri(url);
        var host = u.Host;
        var parts = host.Split('.');
        if (parts.Length > 0)
        {
            string cand = parts[0];
            if (cand.Length > 10) return cand;
        }
    }
    catch { }
    return null;
}

static string FindFirstGltfOrGlbLinkInHtml(string html, string baseUrl)
{
    if (string.IsNullOrEmpty(html)) return null;
    var href = new Regex(@"href\s*=\s*[""'](?<url>[^""']+?\.(glb|gltf)(?:\?[^""']*)?)[""']", RegexOptions.IgnoreCase);
    var m = href.Match(html);
    if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
    var src = new Regex(@"src\s*=\s*[""'](?<url>[^""']+?\.(glb|gltf)(?:\?[^""']*)?)[""']", RegexOptions.IgnoreCase);
    m = src.Match(html);
    if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
    var ipfs = new Regex(@"(?<url>/ipfs/[^""'\s>]+?\.(glb|gltf))", RegexOptions.IgnoreCase);
    m = ipfs.Match(html);
    if (m.Success) return ToAbsoluteIpfsUrl(m.Groups["url"].Value, baseUrl);
    return null;
}

static string ToAbsoluteIpfsUrl(string urlOrPath, string baseUrl)
{
    if (string.IsNullOrEmpty(urlOrPath)) return null;
    urlOrPath = urlOrPath.Trim();
    if (urlOrPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || urlOrPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        return urlOrPath;
    if (urlOrPath.StartsWith("/ipfs/", StringComparison.OrdinalIgnoreCase))
        return "https://ipfs.io" + urlOrPath;
    if (!string.IsNullOrEmpty(baseUrl))
    {
        if (baseUrl.EndsWith("/")) return baseUrl + urlOrPath.TrimStart('/');
        else return baseUrl + "/" + urlOrPath.TrimStart('/');
    }
    return "https://ipfs.io/ipfs/" + urlOrPath;
}

static Transform FindChildByNameRecursive(Transform parent, string name)
{
    if (parent == null || string.IsNullOrEmpty(name)) return null;
    if (string.Equals(parent.name, name, StringComparison.OrdinalIgnoreCase)) return parent;
    foreach (Transform child in parent)
    {
        var found = FindChildByNameRecursive(child, name);
        if (found != null) return found;
    }
    return null;
}
}*/




