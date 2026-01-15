using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using CloudService;
using Unity.UOS.Auth;
using Unity.UOS.CloudSave;
using Unity.UOS.CloudSave.Exception;
using Unity.UOS.CloudSave.Model.Files;
using UnityEngine;

public class TestCRUDSave : MonoBehaviour
{
    private string userID = "2";
    // Start is called before the first frame update
    async void Start()
    {
        await InitSDK();
        await AuthTokenManager.GenerateAccessToken(userID);
        // var saveItems = await CloudSaveSDK.Instance.Files.ListAllAsync();

        var userinfo = await Login(userID);
        Debug.Log("adfdfds"+userinfo.User);
    }

    private async Task<bool> InitSDK()
    {
        // 使用 UOS Launcher 方式初始化SDK, 更多SDK初始化方式见 sdk package sample 目录
        try
        {
            await CloudSaveSDK.InitializeAsync();
            Debug.Log("Save SDK Inited!!!!!!");
            return true;
        }
        catch (CloudSaveClientException e)
        {
            Debug.LogErrorFormat($"failed to initialize sdk, clientEx: {e}");
            throw;
        }
        catch (CloudSaveServerException e)
        {
            Debug.LogErrorFormat($"failed to initialize sdk, serverEx: {e}");
            throw;
        }
        return false;
    }
        async Task<LoginResult> Login(string username)
        {
            // 用户使用时候要替换成自己的 Auth
            // 检查用户是否有存档，
            // 如果没有就是新用户第一次登陆
            //     创建一个存档，把密码存到属性里 (hash一下)
            // 如果存在就检查密码对不对
            var saveItems = await CloudSaveSDK.Instance.Files.ListAllAsync();

            if (saveItems.Count == 0)
            {
                // 新用户-创建
                // 创建存档
                var newUser = new User
                {
                    Username = username,
                    Nickname = username + Helper.GetRandomEmoji(),
                    Diamonds = 500,
                    Coins = 0,
                    LuckPoints = 0,
                    DrawCounts = 0,
                    DrawPool = Helper.NewDrawPool(),
                    Heroes = new Dictionary<string, Item>(),
                    Props = new Dictionary<string, Item>()
                };

                var data = SerializeHelper.SerializeToByteArray(newUser);
                var options = new CreateOptions
                {
                    ProgressType = ProgressType.Linear
                };
                var saveId = await CloudSaveSDK.Instance.Files.CreateAsync(username, data, options);
                Debug.Log("new user!!!");
                return new LoginResult
                {
                    Ok = true,
                    SaveId = saveId,
                    User = newUser
                };
            }

            if (saveItems.Count > 1)
            {
                return new LoginResult
                {
                    Ok = false,
                    Message = "Internal Server Error"
                };
            }

            // 验证密码
            var saveItem = saveItems[0];
            // 读取存档
            var saveData = await CloudSaveSDK.Instance.Files.LoadBytesAsync(saveItem.SaveId);
            var user = SerializeHelper.DeserializeFromByteArray<User>(saveData);
            Debug.Log("net user!!!");

            return new LoginResult
            {
                Ok = true,
                SaveId = saveItem.SaveId,
                User = user
            };
        }
    // Update is called once per frame
    void Update()
    {
        
    }
}
public class LoginResult
{
    public bool Ok { get; set; }
    public string Message { get; set; }
    public string SaveId { get; set; }
    public User User { get; set; }
}
public class User
{
    public string Username { get; set; }
    public string Nickname { get; set; }
    public int Diamonds { get; set; }
    public int Coins { get; set; }
    public int LuckPoints { get; set; }
    public int DrawCounts { get; set; }
    public List<Item> DrawPool { get; set; }
    public Dictionary<string, Item> Heroes { get; set; }
    public Dictionary<string, Item> Props { get; set; }
    public override string ToString()
    {
        return Username+" "+Nickname;
    }
}

public class Item
{
    public int Type { get; set; }
    public int Count { get; set; }
    public int Level { get; set; }
    public string Name { get; set; }
}