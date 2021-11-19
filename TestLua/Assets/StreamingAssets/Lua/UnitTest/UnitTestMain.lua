--
--------------------------------------------------------------------------------
-- 单元测试入口
-- 
--
-- Created by CFD
-- DateTime: 2020.7.24
-- 
--------------------------------------------------------------------------------
--

local UnitTestMain = {}

--local SingletonTest = require "UnitTest.SingletonTest"
--local network = require "UnitTest.NetWorkTest"
--local abTest=require "UnitTest.ABMgrTest"
--local iapTest= require "UnitTest.IAPMgrTest"
local dlgTest= require "UnitTest.Dialog.DialogMgrTest"
function UnitTestMain:Run()
    --SingletonTest:Run()
    --network:Run()
    --abTest:Run()
    --iapTest:Run()
    --dlgTest:Run()
end

return UnitTestMain