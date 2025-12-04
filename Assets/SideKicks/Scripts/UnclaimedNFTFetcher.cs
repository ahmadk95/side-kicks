/*using System;
using System.Numerics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Thirdweb;
using Thirdweb.Unity;

public class UnclaimedNFTFetcher : MonoBehaviour
{
    [Header("Contract Settings")]
    public string contractAddress = "0xAFB6EaFA6b62e5cACF20f4c4a76106BBF9D637ff";
    public int ActiveChainId = 11155111; // Sepolia testnet

    [Header("NFT Slot 1 (Token ID 0)")]
    public Image nft1Image;
    public TextMeshProUGUI nft1DescriptionText;
    public Button nft1ClaimButton;
    private string nft1ImageUrl;

    [Header("NFT Slot 2 (Token ID 1)")]
    public Image nft2Image;
    public TextMeshProUGUI nft2DescriptionText;
    public Button nft2ClaimButton;
    private string nft2ImageUrl;

    [Header("Debug")]
    public TextMeshProUGUI debugText;

    [Serializable]
    public class NftMetadata
    {
        public string name;
        public string description;
        public string image;
        public NftAttribute[] attributes;
    }

    [Serializable]
    public class NftAttribute
    {
        public string trait_type;
        public string value;
    }

    // Call this from a button to check and display unclaimed NFTs
    public async void FetchAndDisplayUnclaimedNFTs()
    {
        SetDebugText("Fetching unclaimed NFTs...");

        await CheckAndDisplayNFT(0, nft1Image, nft1DescriptionText, nft1ClaimButton);
        await CheckAndDisplayNFT(1, nft2Image, nft2DescriptionText, nft2ClaimButton);

        SetDebugText("Finished checking NFTs.");
    }

    private async Task CheckAndDisplayNFT(int tokenId, Image imageComponent, TextMeshProUGUI descriptionText, Button claimButton)
    {
        try
        {
            SetDebugText($"Checking Token ID {tokenId}...");

            // Get contract
            var contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
            if (contract == null)
            {
                SetDebugText($"Failed to load contract for token {tokenId}");
                return;
            }

            // Get wallet
            var wallet = ThirdwebManager.Instance.GetActiveWallet();
            if (wallet == null)
            {
                SetDebugText("No wallet connected. Please connect wallet first.");
                return;
            }

            string owner = await wallet.GetAddress();

            // Check if user owns this token
            BigInteger balance = BigInteger.Zero;
            try
            {
                balance = await ThirdwebContract.Read<BigInteger>(contract, "balanceOf", owner, new BigInteger(tokenId));
                SetDebugText($"Token {tokenId} balance: {balance}");
            }
            catch (Exception ex)
            {
                SetDebugText($"Error checking balance for token {tokenId}: {ex.Message}");
                Debug.LogError(ex);
            }

            // If balance > 0, user already owns it (CLAIMED)
            if (balance > 0)
            {
                SetDebugText($"Token {tokenId} is ALREADY CLAIMED");

                // Disable claim button
                if (claimButton != null)
                {
                    claimButton.interactable = false;
                    claimButton.GetComponentInChildren<TextMeshProUGUI>().text = "Already Claimed";
                }

                // Still fetch and show metadata
                await FetchAndDisplayMetadata(contract, tokenId, imageComponent, descriptionText);
                return;
            }

            // If balance = 0, user does NOT own it (UNCLAIMED)
            SetDebugText($"Token {tokenId} is UNCLAIMED - showing claim button");

            // Enable claim button
            if (claimButton != null)
            {
                claimButton.interactable = true;
                claimButton.GetComponentInChildren<TextMeshProUGUI>().text = "Claim NFT";

                // Remove old listeners and add new one
                claimButton.onClick.RemoveAllListeners();
                claimButton.onClick.AddListener(() => ClaimSpecificNFT(tokenId));
            }

            // Fetch and display metadata
            await FetchAndDisplayMetadata(contract, tokenId, imageComponent, descriptionText);
        }
        catch (Exception ex)
        {
            SetDebugText($"Error checking token {tokenId}: {ex.Message}");
            Debug.LogError(ex);
        }
    }

    private async Task FetchAndDisplayMetadata(ThirdwebContract contract, int tokenId, Image imageComponent, TextMeshProUGUI descriptionText)
    {
        try
        {
            // Read URI
            string uri = await ThirdwebContract.Read<string>(contract, "uri", new BigInteger(tokenId));
            uri = ResolveUriForToken(uri, new BigInteger(tokenId));

            SetDebugText($"Token {tokenId} URI: {uri}");

            if (string.IsNullOrEmpty(uri))
            {
                SetDebugText($"No URI for token {tokenId}");
                return;
            }

            // Download metadata JSON
            string json = await DownloadStringAsync(uri);

            if (string.IsNullOrEmpty(json))
            {
                SetDebugText($"No metadata JSON for token {tokenId}");
                return;
            }

            // Parse JSON
            var metadata = JsonUtility.FromJson<NftMetadata>(json);

            // Update description text
            if (descriptionText != null)
            {
                string displayText = $"<b>{metadata.name}</b>\n{metadata.description}";
                descriptionText.text = displayText;
            }

            // Download and display image
            if (imageComponent != null && !string.IsNullOrEmpty(metadata.image))
            {
                string imageUrl = metadata.image;

                // Convert IPFS to gateway URL
                if (imageUrl.StartsWith("ipfs://"))
                {
                    imageUrl = imageUrl.Replace("ipfs://", "https://ipfs.io/ipfs/");
                }

                SetDebugText($"Loading image from: {imageUrl}");

                // Download texture
                Texture2D texture = await DownloadTextureAsync(imageUrl);

                if (texture != null)
                {
                    // Convert to sprite
                    Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new UnityEngine.Vector2(0.5f, 0.5f));
                    imageComponent.sprite = sprite;
                    SetDebugText($"Image loaded for token {tokenId}");
                }
                else
                {
                    SetDebugText($"Failed to load image for token {tokenId}");
                }
            }
        }
        catch (Exception ex)
        {
            SetDebugText($"Error fetching metadata for token {tokenId}: {ex.Message}");
            Debug.LogError(ex);
        }
    }

    // Called when claim button is clicked
    private async void ClaimSpecificNFT(int tokenId)
    {
        SetDebugText($"Claiming Token ID {tokenId}...");

        bool success = await ClaimNFTByTokenId(tokenId);

        if (success)
        {
            SetDebugText($"Successfully claimed Token ID {tokenId}!");

            // Refresh the display
            await Task.Delay(2000); // Wait 2 seconds for blockchain confirmation
            FetchAndDisplayUnclaimedNFTs();
        }
        else
        {
            SetDebugText($"Failed to claim Token ID {tokenId}");
        }
    }

    // Modified claim function that accepts tokenId parameter
    public async Task<bool> ClaimNFTByTokenId(int tokenId)
    {
        try
        {
            if (string.IsNullOrEmpty(contractAddress))
            {
                SetDebugText("Contract address is not set.");
                return false;
            }

            // Load contract
            var contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
            if (contract == null)
            {
                SetDebugText("Failed to get contract.");
                return false;
            }

            // Get active wallet
            var wallet = ThirdwebManager.Instance.GetActiveWallet();
            if (wallet == null)
            {
                SetDebugText("No active wallet found. Connect your wallet first.");
                return false;
            }

            // Get wallet address
            string receiver = await wallet.GetAddress();
            if (string.IsNullOrEmpty(receiver))
            {
                SetDebugText("Receiver address is empty.");
                return false;
            }

            // Claim parameters
            BigInteger tokenIdBig = new BigInteger(tokenId);
            BigInteger quantity = 1;
            BigInteger weiValue = 0;
            string currency = Constants.NATIVE_TOKEN_ADDRESS;
            BigInteger pricePerToken = BigInteger.Zero;
            var allowlistProof = new object[] { new byte[] { }, BigInteger.Zero, BigInteger.Zero, Constants.ADDRESS_ZERO };
            var data = new byte[] { };

            SetDebugText($"Claiming Token ID {tokenId}...");

            // Execute claim transaction
            ThirdwebTransactionReceipt receipt = null;
            try
            {
                receipt = await ThirdwebContract.Write(
                    wallet,
                    contract,
                    "claim",
                    weiValue,
                    receiver,
                    tokenIdBig,
                    quantity,
                    currency,
                    pricePerToken,
                    allowlistProof,
                    data
                );
            }
            catch (Exception e)
            {
                SetDebugText($"Claim transaction failed: {e.Message}");
                Debug.LogError(e);
                return false;
            }

            if (receipt != null)
            {
                SetDebugText($"✓ Claim successful! Tx: {receipt.TransactionHash}");
                return true;
            }

            SetDebugText("Claim returned null receipt.");
            return false;
        }
        catch (Exception ex)
        {
            SetDebugText($"Claim error: {ex.Message}");
            Debug.LogError(ex);
            return false;
        }
    }

    // Helper: Download image texture
    private Task<Texture2D> DownloadTextureAsync(string url)
    {
        var tcs = new TaskCompletionSource<Texture2D>();

        if (string.IsNullOrEmpty(url))
        {
            tcs.SetResult(null);
            return tcs.Task;
        }

        var uwr = UnityEngine.Networking.UnityWebRequestTexture.GetTexture(url);
        var op = uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
        op.completed += _ =>
        {
            if (uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ConnectionError ||
                uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"Failed to download texture: {uwr.error}");
                tcs.SetResult(null);
            }
            else
            {
                Texture2D texture = UnityEngine.Networking.DownloadHandlerTexture.GetContent(uwr);
                tcs.SetResult(texture);
            }
            uwr.Dispose();
        };
#else
        op.completed += _ =>
        {
            if (uwr.isNetworkError || uwr.isHttpError)
            {
                Debug.LogError($"Failed to download texture: {uwr.error}");
                tcs.SetResult(null);
            }
            else
            {
                Texture2D texture = UnityEngine.Networking.DownloadHandlerTexture.GetContent(uwr);
                tcs.SetResult(texture);
            }
            uwr.Dispose();
        };
#endif

        return tcs.Task;
    }

    // Helper: Download JSON string
    private Task<string> DownloadStringAsync(string url)
    {
        var tcs = new TaskCompletionSource<string>();

        if (string.IsNullOrEmpty(url))
        {
            tcs.SetResult(null);
            return tcs.Task;
        }

        var uwr = UnityEngine.Networking.UnityWebRequest.Get(url);
        var op = uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
        op.completed += _ =>
        {
            if (uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ConnectionError ||
                uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ProtocolError)
            {
                tcs.SetException(new Exception(uwr.error));
            }
            else
            {
                tcs.SetResult(uwr.downloadHandler.text);
            }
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

    // Helper: Resolve IPFS URIs
    private string ResolveUriForToken(string uri, BigInteger tokenId)
    {
        if (string.IsNullOrEmpty(uri)) return uri;

        // Replace {id} placeholder
        if (uri.Contains("{id}"))
        {
            uri = uri.Replace("{id}", tokenId.ToString());
        }

        // Convert ipfs:// to gateway URL
        if (uri.StartsWith("ipfs://"))
        {
            uri = uri.Replace("ipfs://ipfs/", "ipfs://");
            var path = uri.Substring("ipfs://".Length);
            return $"https://ipfs.io/ipfs/{path}";
        }

        return uri;
    }

    // Helper: Update debug text UI
    private void SetDebugText(string text)
    {
        Debug.LogError($"[UnclaimedNFT] {text}");

        if (debugText != null)
        {
            debugText.text = text;
        }
    }
}*/

using GLTFast;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Thirdweb;
using Thirdweb.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;


public class UnclaimedNFTFetcher : MonoBehaviour
{

    [Header("Contract Settings")]
    public string contractAddress = "YOUR_CONTRACT_ADDRESS";
    public int ActiveChainId = 11155111; // Sepolia testnet

    [Header("NFT Slot 1 (Token ID 0)")]
    public Image nft1Image;
    public TextMeshProUGUI nft1DescriptionText;
    public Button nft1ClaimButton;
    public GameObject nft1GameObject; // NEW: GameObject to show when NFT 0 exists
    public bool useNFT1 = false;

    [Header("NFT Slot 2 (Token ID 1)")]
    public Image nft2Image;
    public TextMeshProUGUI nft2DescriptionText;
    public Button nft2ClaimButton;
    public GameObject nft2GameObject; // NEW: GameObject to show when NFT 1 exists
    public bool useNFT2 = false;

    [Header("No NFT Message")]
    public TextMeshProUGUI noNFTText; // NEW: Text to show when no NFTs exist

    [Header("Debug")]
    public TextMeshProUGUI debugText;

    private bool nft0Exists = false; // Track if NFT 0 exists
    private bool nft1Exists = false; // Track if NFT 1 exists

    [Serializable]
    public class NftMetadata
    {
        public string name;
        public string description;
        public string image;
        public NftAttribute[] attributes;
    }

    [Serializable]
    public class NftAttribute
    {
        public string trait_type;
        public string value;
    }

    // ==================== INITIALIZATION ====================

    private void Start()
    {
        // By default, hide both GameObjects and show "No NFT" text
        InitializeUI();
    }

    private void InitializeUI()
    {
        if (nft1GameObject != null) nft1GameObject.SetActive(false);
        if (nft2GameObject != null) nft2GameObject.SetActive(false);

        if (noNFTText != null)
        {
            noNFTText.gameObject.SetActive(true);
            noNFTText.text = "No Any NFT Exist on this contract";
        }
    }

    // ==================== FETCHING FUNCTIONALITY ====================

    // Call this from a button to fetch and display unclaimed NFTs
    public async void FetchAndDisplayUnclaimedNFTs()
    {
        SetDebugText("Fetching unclaimed NFTs...");

        // Reset tracking
        nft0Exists = false;
        nft1Exists = false;

        // Check both NFTs
        await CheckAndDisplayNFT(0, nft1Image, nft1DescriptionText, nft1ClaimButton, nft1GameObject);
        await CheckAndDisplayNFT(1, nft2Image, nft2DescriptionText, nft2ClaimButton, nft2GameObject);

        // Update UI based on whether any NFTs exist
        UpdateNoNFTTextVisibility();

        SetDebugText("Finished checking NFTs.");
    }

    private async Task CheckAndDisplayNFT(int tokenId, Image imageComponent, TextMeshProUGUI descriptionText, Button claimButton, GameObject nftGameObject)
    {
        try
        {
            SetDebugText($"Checking Token ID {tokenId}...");

            // Get contract
            var contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
            if (contract == null)
            {
                SetDebugText($"Failed to load contract for token {tokenId}");
                return;
            }

            // Check if this NFT exists on the contract (check total supply or URI)
            bool nftExists = await CheckIfNFTExists(contract, tokenId);

            if (!nftExists)
            {
                SetDebugText($"Token {tokenId} does NOT exist on contract");
                // Keep GameObject hidden
                if (nftGameObject != null) nftGameObject.SetActive(false);
                return;
            }

            // Mark that this NFT exists
            if (tokenId == 0) nft0Exists = true;
            if (tokenId == 1) nft1Exists = true;

            // Show the GameObject since NFT exists
            if (nftGameObject != null) nftGameObject.SetActive(true);

            // Get wallet
            var wallet = ThirdwebManager.Instance.GetActiveWallet();
            if (wallet == null)
            {
                SetDebugText("No wallet connected. Please connect wallet first.");
                return;
            }

            string owner = await wallet.GetAddress();

            // Check if user owns this token
            BigInteger balance = BigInteger.Zero;
            try
            {
                balance = await ThirdwebContract.Read<BigInteger>(contract, "balanceOf", owner, new BigInteger(tokenId));
                SetDebugText($"Token {tokenId} balance: {balance}");
            }
            catch (Exception ex)
            {
                SetDebugText($"Error checking balance for token {tokenId}: {ex.Message}");
                Debug.LogError(ex);
            }

            // If balance > 0, user already owns it (CLAIMED)
            if (balance > 0)
            {
                SetDebugText($"Token {tokenId} is ALREADY CLAIMED");

                // Disable claim button
                if (claimButton != null)
                {
                    claimButton.interactable = true;
                    var btnText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
                    if (btnText != null) btnText.text = "UseNFT";
                    if (tokenId == 0) useNFT1 = true;
                    if (tokenId == 1) useNFT2 = true;
                }

                // Still fetch and show metadata
                await FetchAndDisplayMetadata(contract, tokenId, imageComponent, descriptionText);
                return;
            }

            // If balance = 0, user does NOT own it (UNCLAIMED)
            SetDebugText($"Token {tokenId} is UNCLAIMED - showing claim button");

            // Enable claim button and attach click handler
            if (claimButton != null)
            {
                claimButton.interactable = true;
                var btnText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
                if (btnText != null) btnText.text = "Claim NFT";

                // Remove old listeners and add new one
                claimButton.onClick.RemoveAllListeners();
                int capturedTokenId = tokenId; // Capture for lambda
                claimButton.onClick.AddListener(() => ClaimNFT(capturedTokenId, claimButton));
            }

            // Fetch and display metadata
            await FetchAndDisplayMetadata(contract, tokenId, imageComponent, descriptionText);
        }
        catch (Exception ex)
        {
            SetDebugText($"Error checking token {tokenId}: {ex.Message}");
            Debug.LogError(ex);
        }
    }

    // ==================== CHECK IF NFT EXISTS ====================

    private async Task<bool> CheckIfNFTExists(ThirdwebContract contract, int tokenId)
    {
        try
        {
            // Try to get the token URI - if it exists, the NFT exists
            string uri = await ThirdwebContract.Read<string>(contract, "uri", new BigInteger(tokenId));
            return !string.IsNullOrEmpty(uri);
        }
        catch
        {
            // If we get an error, the NFT probably doesn't exist
            return false;
        }
    }

    // ==================== UPDATE NO NFT TEXT ====================

    private void UpdateNoNFTTextVisibility()
    {
        if (noNFTText != null)
        {
            // Show text only if NEITHER NFT exists
            bool anyNFTExists = nft0Exists || nft1Exists;
            noNFTText.gameObject.SetActive(!anyNFTExists);
        }
    }

    // ==================== REMAINING METHODS (Keep your existing methods) ====================



    /* [Header("Contract Settings")]
     public string contractAddress = "YOUR_CONTRACT_ADDRESS";
     public int ActiveChainId = 11155111; // Sepolia testnet

     [Header("NFT Slot 1 (Token ID 0)")]
     public Image nft1Image;
     public TextMeshProUGUI nft1DescriptionText;
     public Button nft1ClaimButton;
     public bool useNFT1 = false;

     [Header("NFT Slot 2 (Token ID 1)")]
     public Image nft2Image;
     public TextMeshProUGUI nft2DescriptionText;
     public Button nft2ClaimButton;
     public bool useNFT2 = false;

     [Header("Debug")]
     public TextMeshProUGUI debugText;

     [Serializable]
     public class NftMetadata
     {
         public string name;
         public string description;
         public string image;
         public NftAttribute[] attributes;
     }

     [Serializable]
     public class NftAttribute
     {
         public string trait_type;
         public string value;
     }

     // ==================== FETCHING FUNCTIONALITY ====================

     // Call this from a button to fetch and display unclaimed NFTs
     public async void FetchAndDisplayUnclaimedNFTs()
     {
         SetDebugText("Fetching unclaimed NFTs...");

         await CheckAndDisplayNFT(0, nft1Image, nft1DescriptionText, nft1ClaimButton);
         await CheckAndDisplayNFT(1, nft2Image, nft2DescriptionText, nft2ClaimButton);

         SetDebugText("Finished checking NFTs.");
     }

     private async Task CheckAndDisplayNFT(int tokenId, Image imageComponent, TextMeshProUGUI descriptionText, Button claimButton)
     {
         try
         {
             SetDebugText($"Checking Token ID {tokenId}...");

             // Get contract
             var contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
             if (contract == null)
             {
                 SetDebugText($"Failed to load contract for token {tokenId}");
                 return;
             }

             // Get wallet
             var wallet = ThirdwebManager.Instance.GetActiveWallet();
             if (wallet == null)
             {
                 SetDebugText("No wallet connected. Please connect wallet first.");
                 return;
             }

             string owner = await wallet.GetAddress();

             // Check if user owns this token
             BigInteger balance = BigInteger.Zero;
             try
             {
                 balance = await ThirdwebContract.Read<BigInteger>(contract, "balanceOf", owner, new BigInteger(tokenId));
                 SetDebugText($"Token {tokenId} balance: {balance}");
             }
             catch (Exception ex)
             {
                 SetDebugText($"Error checking balance for token {tokenId}: {ex.Message}");
                 Debug.LogError(ex);
             }

             // If balance > 0, user already owns it (CLAIMED)
             if (balance > 0)
             {
                 SetDebugText($"Token {tokenId} is ALREADY CLAIMED");

                 // Disable claim button
                 if (claimButton != null)
                 {
                     claimButton.interactable = true;
                     var btnText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
                     if (btnText != null) btnText.text = "UseNFT";
                     if (tokenId == 0) useNFT1 = true;
                     if (tokenId == 1) useNFT2 = true;

                 }

                 // Still fetch and show metadata
                 await FetchAndDisplayMetadata(contract, tokenId, imageComponent, descriptionText);
                 return;
             }

             // If balance = 0, user does NOT own it (UNCLAIMED)
             SetDebugText($"Token {tokenId} is UNCLAIMED - showing claim button");

             // Enable claim button and attach click handler
             if (claimButton != null)
             {
                 claimButton.interactable = true;
                 var btnText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
                 if (btnText != null) btnText.text = "Claim NFT";

                 // Remove old listeners and add new one
                 claimButton.onClick.RemoveAllListeners();
                 int capturedTokenId = tokenId; // Capture for lambda
                 claimButton.onClick.AddListener(() => ClaimNFT(capturedTokenId, claimButton));
             }

             // Fetch and display metadata
             await FetchAndDisplayMetadata(contract, tokenId, imageComponent, descriptionText);
         }
         catch (Exception ex)
         {
             SetDebugText($"Error checking token {tokenId}: {ex.Message}");
             Debug.LogError(ex);
         }
     }*/

    private async Task FetchAndDisplayMetadata(ThirdwebContract contract, int tokenId, Image imageComponent, TextMeshProUGUI descriptionText)
    {
        try
        {
            // Read URI
            string uri = await ThirdwebContract.Read<string>(contract, "uri", new BigInteger(tokenId));
            uri = ResolveUriForToken(uri, new BigInteger(tokenId));

            SetDebugText($"Token {tokenId} URI: {uri}");

            if (string.IsNullOrEmpty(uri))
            {
                SetDebugText($"No URI for token {tokenId}");
                return;
            }

            // Download metadata JSON
            string json = await DownloadStringAsync(uri);

            if (string.IsNullOrEmpty(json))
            {
                SetDebugText($"No metadata JSON for token {tokenId}");
                return;
            }

            // Parse JSON
            var metadata = JsonUtility.FromJson<NftMetadata>(json);

            // Update description text
            if (descriptionText != null && metadata != null)
            {
                string displayText = $"<b>{metadata.name}</b>\n{metadata.description}";
                descriptionText.text = displayText;
            }

            // Download and display image
            if (imageComponent != null && metadata != null && !string.IsNullOrEmpty(metadata.image))
            {
                string imageUrl = metadata.image;

                // Convert IPFS to gateway URL
                if (imageUrl.StartsWith("ipfs://"))
                {
                    imageUrl = imageUrl.Replace("ipfs://", "https://ipfs.io/ipfs/");
                }

                SetDebugText($"Loading image from: {imageUrl}");

                // Download texture
                Texture2D texture = await DownloadTextureAsync(imageUrl);

                if (texture != null)
                {
                    // Convert to sprite
                    Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new UnityEngine.Vector2(0.5f, 0.5f));
                    imageComponent.sprite = sprite;
                    SetDebugText($"Image loaded for token {tokenId}");
                }
                else
                {
                    SetDebugText($"Failed to load image for token {tokenId}");
                }
            }
        }
        catch (Exception ex)
        {
            SetDebugText($"Error fetching metadata for token {tokenId}: {ex.Message}");
            Debug.LogError(ex);
        }
    }

    // ==================== CLAIMING FUNCTIONALITY ====================

    // Call this from button 0 onClick event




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



 







    private async Task<T> WithTimeout<T>(Task<T> task, int timeoutMs)
    {
        var timeoutTask = Task.Delay(timeoutMs);
        var finished = await Task.WhenAny(task, timeoutTask);
        if (finished == timeoutTask)
            throw new TimeoutException($"Operation timed out after {timeoutMs} ms");
        // if task faulted, await it to rethrow the exception
        return await task;
    }



    public async Task<string> FetchOwnedNftJsonsAsync(BigInteger tokenId)
    {
        SetDebugText($"START FetchOwnedNftJsonsAsync tokenId={tokenId}");

        if (string.IsNullOrEmpty(contractAddress))
        {
            SetDebugText("contractAddress not set. Aborting.");
            return null;
        }

        // load contract
        ThirdwebContract contract = null;
        try
        {
            contract = await ThirdwebManager.Instance.GetContract(address: contractAddress, chainId: ActiveChainId);
            if (contract == null)
            {
                SetDebugText("Failed to load contract. Aborting.");
                return null;
            }
            SetDebugText($"Contract loaded: {contract.Address}");
        }
        catch (Exception ex)
        {
            SetDebugText($"Exception while loading contract: {ex.Message}");
            return null;
        }

        // get wallet & owner address
        var wallet = ThirdwebManager.Instance.GetActiveWallet();
        if (wallet == null)
        {
            SetDebugText("No active wallet connected. Aborting.");
            return null;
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
            return null;
        }

        SetDebugText($"Checking tokenId={tokenId}");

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
                    SetDebugText($"fallback balanceOf failed for tokenId {tokenId}: {exFallback.Message}. Aborting.");
                    return null;
                }
            }

            if (balance <= 0)
            {
                SetDebugText($"Owner DOES NOT own tokenId {tokenId} (balance={balance}). Aborting.");
                return null; // not owned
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
                    return null;
                }
                catch (Exception readEx)
                {
                    // show full exception to console and UI
                    AppendDebug($"uri({tokenId}) read failed (exception): {readEx.GetType().Name} : {readEx.Message}");
                    Debug.LogException(readEx);
                    return null;
                }
            }
            catch (Exception eUriOuter)
            {
                AppendDebug($"Unexpected error before uri read: {eUriOuter.Message}");
                Debug.LogException(eUriOuter);
                return null;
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
                return null;
            }

            // download JSON (with timeout)
            string json = null;
            try
            {
                if (string.IsNullOrEmpty(uri))
                {
                    AppendDebug($"Resolved URI empty for token {tokenId} - aborting.");
                    return null;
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
                    return null;
                }
                catch (Exception dlEx)
                {
                    AppendDebug($"Download failed for {uri}: {dlEx.GetType().Name}: {dlEx.Message}");
                    Debug.LogException(dlEx);
                    return null;
                }
            }
            catch (Exception exDlOuter)
            {
                AppendDebug($"Unexpected error during download: {exDlOuter.Message}");
                Debug.LogException(exDlOuter);
                return null;
            }

            // parse JSON and extract MetaData1
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    // parse to C# class using Unity's JsonUtility
                    var parsed = JsonUtility.FromJson<NftTemplate>(json);

                    // assign to public Unity variables for inspection (kept as in original)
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

                    // return the fetched value
                    return fetchedMetaData1;
                }
                catch (Exception exParse)
                {
                    AppendDebug($"JSON parsing failed: {exParse.Message}");
                    Debug.LogException(exParse);
                    return null;
                }
            }
            else
            {
                AppendDebug($"Downloaded JSON empty for token {tokenId}.");
                return null;
            }
        }
        catch (Exception exDlOuter)
        {
            AppendDebug($"Unexpected error during processing: {exDlOuter.Message}");
            Debug.LogException(exDlOuter);
            return null;
        }
    }

    // convenience overload for int token ids:
    public Task<string> FetchOwnedNftJsonsAsync(int tokenIdInt)
    {
        return FetchOwnedNftJsonsAsync(new BigInteger(tokenIdInt));
    }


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



    public async void ClaimNFTIndex0()
    {
        if (useNFT1)
        {
            string metaData1 = await FetchOwnedNftJsonsAsync(0);
            Debug.LogWarning("MetaData1Value Is " + metaData1);
            StartReplaceForAssignedCharacter(metaData1);
        }
        else
        {
            await ClaimNFT(0, nft1ClaimButton);
        }

    }


    // Call this from button 1 onClick event
    public async void ClaimNFTIndex1()
    {
        if (useNFT2)
        {
            string metaData1 = await FetchOwnedNftJsonsAsync(1);
            Debug.LogWarning("MetaData1Value Is " + metaData1);
            StartReplaceForAssignedCharacter(metaData1);
        }
        else
        {
            await ClaimNFT(1, nft2ClaimButton);
        }
    }

    // Main claim function
    private async Task ClaimNFT(int tokenIdIndex, Button claimButton)
    {
        SetDebugText($"Starting claim for Token ID {tokenIdIndex}...");

        // Add logging
        Debug.LogError($"[CLAIM DEBUG] Token ID to claim: {tokenIdIndex}");
        Debug.LogError($"[CLAIM DEBUG] Contract: {contractAddress}");
        Debug.LogError($"[CLAIM DEBUG] Chain: {ActiveChainId}");

        // Disable button immediately
        if (claimButton != null)
        {
            claimButton.interactable = false;
            var buttonText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null) buttonText.text = "Claiming...";
        }

        // Call your exact claim function
        bool success = await ClaimOneToSelfAsync(tokenIdIndex);

        if (success)
        {
            SetDebugText($"✓ Successfully claimed Token ID {tokenIdIndex}!");

            // Keep button disabled
            if (claimButton != null)
            {
                claimButton.interactable = true;
                var buttonText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
                if(tokenIdIndex == 0) useNFT1 = true;
                if(tokenIdIndex == 1) useNFT2 = true;
                if (buttonText != null) buttonText.text = "use NFT";
            }
        }
        else
        {
            SetDebugText($"❌ Failed to claim Token ID {tokenIdIndex}. Check console for details.");

            // Re-enable button on failure
            if (claimButton != null)
            {
                claimButton.interactable = true;
                var buttonText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null) buttonText.text = "Claim NFT";
            }
        }
    }

    // YOUR EXACT CLAIM CODE - Only tokenId changed
    public async Task<bool> ClaimOneToSelfAsync(int tokenIdIndex)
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
            // 4) Claim setup - ONLY THIS LINE CHANGED
            BigInteger tokenId = tokenIdIndex; // Changed from: BigInteger tokenId = 0;
            BigInteger quantity = 1;
            BigInteger weiValue = 0;
            string currency = Constants.NATIVE_TOKEN_ADDRESS;
            BigInteger pricePerToken = BigInteger.Zero;
            var allowlistProof = new object[] { new byte[] { }, BigInteger.Zero, BigInteger.Zero, Constants.ADDRESS_ZERO };
            var data = new byte[] { };

            // DEBUG LOGGING
            Debug.LogError($"[CLAIM] About to claim with params:");
            Debug.LogError($"[CLAIM]   receiver: {receiver}");
            Debug.LogError($"[CLAIM]   tokenId: {tokenId}");
            Debug.LogError($"[CLAIM]   quantity: {quantity}");
            Debug.LogError($"[CLAIM]   currency: {currency}");
            Debug.LogError($"[CLAIM]   pricePerToken: {pricePerToken}");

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

    // ==================== HELPER FUNCTIONS ====================

    private Task<Texture2D> DownloadTextureAsync(string url)
    {
        var tcs = new TaskCompletionSource<Texture2D>();

        if (string.IsNullOrEmpty(url))
        {
            tcs.SetResult(null);
            return tcs.Task;
        }

        var uwr = UnityEngine.Networking.UnityWebRequestTexture.GetTexture(url);
        var op = uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
        op.completed += _ =>
        {
            if (uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ConnectionError ||
                uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"Failed to download texture: {uwr.error}");
                tcs.SetResult(null);
            }
            else
            {
                Texture2D texture = UnityEngine.Networking.DownloadHandlerTexture.GetContent(uwr);
                tcs.SetResult(texture);
            }
            uwr.Dispose();
        };
#else
        op.completed += _ =>
        {
            if (uwr.isNetworkError || uwr.isHttpError)
            {
                Debug.LogError($"Failed to download texture: {uwr.error}");
                tcs.SetResult(null);
            }
            else
            {
                Texture2D texture = UnityEngine.Networking.DownloadHandlerTexture.GetContent(uwr);
                tcs.SetResult(texture);
            }
            uwr.Dispose();
        };
#endif

        return tcs.Task;
    }

    private Task<string> DownloadStringAsync(string url)
    {
        var tcs = new TaskCompletionSource<string>();

        if (string.IsNullOrEmpty(url))
        {
            tcs.SetResult(null);
            return tcs.Task;
        }

        var uwr = UnityEngine.Networking.UnityWebRequest.Get(url);
        var op = uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
        op.completed += _ =>
        {
            if (uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ConnectionError ||
                uwr.result == UnityEngine.Networking.UnityWebRequest.Result.ProtocolError)
            {
                tcs.SetException(new Exception(uwr.error));
            }
            else
            {
                tcs.SetResult(uwr.downloadHandler.text);
            }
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

    private string ResolveUriForToken(string uri, BigInteger tokenId)
    {
        if (string.IsNullOrEmpty(uri)) return uri;

        // Replace {id} placeholder
        if (uri.Contains("{id}"))
        {
            uri = uri.Replace("{id}", tokenId.ToString());
        }

        // Convert ipfs:// to gateway URL
        if (uri.StartsWith("ipfs://"))
        {
            uri = uri.Replace("ipfs://ipfs/", "ipfs://");
            var path = uri.Substring("ipfs://".Length);
            return $"https://ipfs.io/ipfs/{path}";
        }

        return uri;
    }

    private void SetDebugText(string text)
    {
        Debug.LogError($"[NFTFetcherClaimer] {text}");

        if (debugText != null)
        {
            debugText.text = text;
        }
    }






























    public GameEntryPoint GameEntryPointObject;

    [Header("IPFS input")]
    //public string baseIpfsUrl = "https://ipfs.io/ipfs/bafybeifina4x7lfbmykntgjqq7ntgjzlrtsj75yazihwxdtcucybgbptwe";
    string ipfsPrefix = "https://ipfs.io/ipfs/";
    public string knownFileName = "NewFoxy2.glb";
    public string targetTextureName = "BaseTexture"; // Exact texture name to find in GLB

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
    public void StartReplaceForAssignedCharacter(string IPFS)
    {
        string baseIpfsUrl = ipfsPrefix + IPFS;

        targetCharacter = GameEntryPointObject != null ? GameEntryPointObject.spawnedCharacter : targetCharacter;

        if (targetCharacter == null)
        {
            Debug.LogError("[WebGLBodyReplacer] targetCharacter not assigned. Make sure character is spawned first!");
            return;
        }

        Debug.LogError($"[WebGLBodyReplacer] Starting replacement for character: {targetCharacter.name}");
        StartCoroutine(DownloadImportAndAssignCoroutine(baseIpfsUrl, knownFileName, targetCharacter));
    }

    // Call this from button - pass specific character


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


















