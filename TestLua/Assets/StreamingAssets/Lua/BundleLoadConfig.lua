--[[
   Created by Quanquan.L
   Date: 2021-02-24
   Time: 17:11
   Des:
        本Lua文件对应的加载bundle是写死在LuaAdapter的InitBundleLoadConfig方法中的
        
        其他Lua逻辑代码的加载bundle读取的是BundleName2LuaFilePath表
            Key是Bundle名
            值为所有需要打在此Bundle的文件列表，
                文件名支持通配符号*和**，
                Framework.* 表示只是Framework文件夹内的所有文件，不包含其子文件夹内的文件
                Framework.** 表示Framework文件内及其递归的所有的子文件夹内的文件
        
        另有一部分如短线活动的实例化活动配置，是在活动启动时，调用LuaAdapter:AddLuaNameToBundleName()方法动态加入的。
--]]


BundleLoadConfig =
{
    BundleName2LuaFilePath =
    {
        ["framework_lua"] =
        {
            "GameMain",
            "Framework.**",
            "Global.*",
        },
        ["hotfix_lua"]=
        {
            "GameHotFix",
            "HotFix.**"
        },
        ["unittest_lua"] = 
        {
            "UnitTest.**",
        },
        ["gamelogic_lua"]=
        {
            "GameLogic.*",
            "GameLogic.Dialog.*",
            "GameLogic.Util.*"
        },
        ["item_module_lua"] =
        {
            "GameLogic.ItemMgr.*"
        },
        ["trigger_module_lua"] =
        {
            "GameLogic.Trigger.**"
        },
        ["act_mgr_lua"]=
        {
            "GameLogic.Activity.*"
        },
        ["short_act_mgr_lua"]=
        {
            "GameLogic.ShortActivity.*"
        },
        ["couponact_lua"] =
        {
            "GameLogic.Activity.CouponActivity.*"
        },
        ["primedeal_lua"] =
        {
            "GameLogic.Activity.PrimeDeal.*"
        },
        ["towerpicker_lua"] = 
        {
            "GameLogic.Activity.TowerPicker.*"
        },
        ["adtask_lua"] =
        {
            "GameLogic.Activity.AdTask.*"
        },
        ["treasurerush_lua"]=
        {
            "GameLogic.Activity.TreasureRush.*"   
        },
        ["parallel_act_lua"] =
        {
            "GameLogic.ShortActivity.ParallelAct.*",
        },
        ["sever_activity_lua"] =
        {
            "GameLogic.ActivitySever.*",
        },
        ["newtask_lua"] = 
        {
            "GameLogic.NewTask.*",
            "GameLogic.NewTask.Task.*",
        },
        ["questplus_lua"] = 
        {
            "GameLogic.ActivitySever.QuestPlus.*"
        },
        ["dailyquest_lua"] = {
            "GameLogic.ActivitySever.NewDailyQuest.*"
        },
        ["missionpass_lua"] = {
            "GameLogic.Activity.MissionPass.*"
        },
        ["mailsystem_lua"] = {
            "GameLogic.MailSystem.**"
        },
        ["buffsystem_lua"] = {
            "GameLogic.BuffSystem.**"   
        },
        ["itemsystem_lua"] = {
            "GameLogic.ItemSystem.**"
        },
        ["externalitem_lua"] = {
            "GameLogic.ExternalItem.**"
        },
        ["entrancemgr_lua"] = {
            "GameLogic.ProgressMgr.*"
        }
    }
}

function BundleLoadConfig.InitConfig()
    for bundleName, LuaFileList in pairs(BundleLoadConfig.BundleName2LuaFilePath) do
        for k, fileName in ipairs(LuaFileList) do
            CS.LuaFramework.LuaAdapter.GetInstance():AddLuaNameToBundleName(fileName, bundleName)
        end
    end
end

function BundleLoadConfig.GetBundleList()
    local bundleList = ""
    local index = 0
    for bundleName, LuaFileList in pairs(BundleLoadConfig.BundleName2LuaFilePath) do
        if index ~= 0 then
            bundleList = bundleList .. ','
        end
        index = index + 1
        bundleList = bundleList .. bundleName
    end
    return bundleList
end

function BundleLoadConfig.GetFileListByBundle(bundleName)
    if BundleLoadConfig.BundleName2LuaFilePath[bundleName] ~= nil then
        local fileList = ""
        local index = 0
        for k, fileName in ipairs(BundleLoadConfig.BundleName2LuaFilePath[bundleName]) do
            if index ~= 0 then
                fileList = fileList .. ','
            end
            index = index + 1
            fileList = fileList .. fileName
        end
        return fileList
    end
    return ""
end