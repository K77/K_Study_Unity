package.cpath = package.cpath .. ';/Users/k/Library/Application Support/JetBrains/Rider2021.1/plugins/EmmyLua/classes/debugger/emmy/mac/?.dylib'
local dbg = require('emmy_core')
dbg.tcpConnect('localhost', 9966)

require 'Global'

LuaMain = {}

function LuaMain:Init()
    print("LuaMain:Init()")
    require 'Test.TestIndex'
    
    root = FindObj("Root")
    obj = LoadObj("Cube")
    CS.LuaAdapter.SetObjParent(obj,root)
    --LoadRes("Cube",function(res)  
    --    print("load complete!!")
    --end)
end

function LuaMain:Update()
    --print("LuaMain:Update()")
end
