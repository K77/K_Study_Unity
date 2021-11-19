--
--------------------------------------------------------------------------------
-- Lua全局工具类
--
-- Created by CFD
-- DateTime: 2020.6.13
-- 
--------------------------------------------------------------------------------
--

-- 对象判空
function IsNull(unity_object)
	if unity_object == nil then
		return true
	end
	
	if type(unity_object) == "userdata" and unity_object.IsNull ~= nil then
		return unity_object:IsNull()
	end
	
	return false
end

-- 将字符串转换为boolean值
function ToBoolean(s)
	local transform_map = {
		["true"] = true,
		["false"] = false,
	}

	return transform_map[s]
end

-- 生成UUID的方法
function UUID()
	local template ='xxxx-xxxx-xxxx-xxxx-'
	return string.gsub(template, '[x]',
			function (c)
				return string.format('%x', math.random(0, 0xf))
			end)..os.time()
end

-- table 判空
function IsTableEmpty(tbl)
	if next(tbl) ~= nil then
		return false
	else
		return true
	end
end

-- 深拷贝对象
function DeepCopy(object)
	local lookup_table = {}
	
	local function _copy(object)
		if type(object) ~= "table" then
			return object
		elseif lookup_table[object] then
			return lookup_table[object]
		end

		local new_table = {}
		lookup_table[object] = new_table
		for index, value in pairs(object) do
			new_table[_copy(index)] = _copy(value)
		end

		return setmetatable(new_table, getmetatable(object))
	end

	return _copy(object)
end

-- 第一次启动时，设置随机数种子，并把第一次的伪随机使用掉
math.randomseed(os.time())
math.random(1, 100)


local unpack = unpack or table.unpack

-- 解决原生pack的nil截断问题，SafePack与SafeUnpack要成对使用
function SafePack(...)
	local params = {...}
	params.n = select('#', ...)
	return params
end

-- 解决原生unpack的nil截断问题，SafePack与SafeUnpack要成对使用
function SafeUnpack(safe_pack_tb)
	return unpack(safe_pack_tb, 1, safe_pack_tb.n)
end

-- 对两个SafePack的表执行连接
function ConcatSafePack(safe_pack_l, safe_pack_r)
	local concat = {}
	for i = 1,safe_pack_l.n do
		concat[i] = safe_pack_l[i]
	end
	for i = 1,safe_pack_r.n do
		concat[safe_pack_l.n + i] = safe_pack_r[i]
	end
	concat.n = safe_pack_l.n + safe_pack_r.n
	return concat
end

-- 闭包绑定
function Bind(self, func, ...)
	assert(self == nil or type(self) == "table")
	assert(func ~= nil and type(func) == "function")
	local params = nil
	if self == nil then
		params = SafePack(...)
	else
		params = SafePack(self, ...)
	end
	return function(...)
		local args = ConcatSafePack(params, SafePack(...))
		func(SafeUnpack(args))
	end
end

-- 回调绑定
-- 重载形式：
-- 1、成员函数、私有函数绑定：BindCallback(obj, callback, ...)
-- 2、闭包绑定：BindCallback(callback, ...)
function BindCallback(...)
	local bindFunc = nil
	local params = SafePack(...)
	assert(params.n >= 1, "BindCallback : error params count!")
	if type(params[1]) == "table" and type(params[2]) == "function" then
		bindFunc = Bind(...)
	elseif type(params[1]) == "function" then
		bindFunc = Bind(nil, ...)
	else
		error("BindCallback : error params list!")
	end
	return bindFunc
end


-- 序列化表
function Serialize(tb, flag)
	local result = ""
	result = string.format("%s{", result)

	local filter = function(str)
		str = string.gsub(str, "%[", " ")
		str = string.gsub(str, "%]", " ")
		str = string.gsub(str, '\"', " ")
		str	= string.gsub(str, "%'", " ")
		str	= string.gsub(str, "\\", " ")
		str	= string.gsub(str, "%%", " ")
		return str
	end

	for k,v in pairs(tb) do
		if type(k) == "number" then
			if type(v) == "table" then
				result = string.format("%s[%d]=%s,", result, k, Serialize(v))
			elseif type(v) == "number" then
				result = string.format("%s[%d]=%d,", result, k, v)
			elseif type(v) == "string" then
				result = string.format("%s[%d]=%q,", result, k, v)
			elseif type(v) == "boolean" then
				result = string.format("%s[%d]=%s,", result, k, tostring(v))
			else
				if flag then
					result = string.format("%s[%d]=%q,", result, k, type(v))
				else
					error("the type of value is a function or userdata")
				end
			end
		else
			if type(v) == "table" then
				result = string.format("%s%s=%s,", result, k, Serialize(v, flag))
			elseif type(v) == "number" then
				result = string.format("%s%s=%d,", result, k, v)
			elseif type(v) == "string" then
				result = string.format("%s%s=%q,", result, k, v)
			elseif type(v) == "boolean" then
				result = string.format("%s%s=%s,", result, k, tostring(v))
			else
				if flag then
					result = string.format("%s[%s]=%q,", result, k, type(v))
				else
					error("the type of value is a function or userdata")
				end
			end
		end
	end
	result = string.format("%s}", result)
	return result
end

----反序列化
function UnSerialize(lua)
	local t = type(lua)
	if t == "nil" or lua == "" then
		return nil
	elseif t == "number" or t == "string" or t == "boolean" then
		lua = tostring(lua)
	else
		error("can not unserialize a " .. t .. " type.")
	end
	lua = "return " .. lua
	local func = load(lua)
	if func == nil then
		return nil
	end
	return func()
end

-- 加载模块
function import(moduleName, currentModuleName)
    local currentModuleNameParts
    local moduleFullName = moduleName
    local offset = 1

    while true do
        if string.byte(moduleName, offset) ~= 46 then -- .
            moduleFullName = string.sub(moduleName, offset)
            if currentModuleNameParts and #currentModuleNameParts > 0 then
                moduleFullName = table.concat(currentModuleNameParts, ".") .. "." .. moduleFullName
            end
            break
        end
        offset = offset + 1

        if not currentModuleNameParts then
            if not currentModuleName then
                local n,v = debug.getlocal(3, 1)
                currentModuleName = v
            end

            currentModuleNameParts = string.split(currentModuleName, ".")
        end
        table.remove(currentModuleNameParts, #currentModuleNameParts)
    end

    return require(moduleFullName)
end

-- 用新加载模块替换老模块
function reimport(name)
    local package = package
    package.loaded[name] = nil
    package.preload[name] = nil
    return require(name)    
end

math.randomseed(tonumber(tostring(os.time()):reverse():sub(1,6)))
-- 洗牌算法
function shuffle(targetTbl)
	local tblLen = #targetTbl
	while(tblLen > 0)
	do
		local idx = math.random(tblLen)
		targetTbl[tblLen], targetTbl[idx] = targetTbl[idx], targetTbl[tblLen]
		tblLen = tblLen - 1
	end
	return targetTbl
end

--计算表的长度
function table_leng(t)
	local leng=0
	for k, v in pairs(t) do
		leng=leng+1
	end
	return leng;
end

--小数后保留N位 mode = 0.01 保留2位小数,四舍五入
function decimal_mod(num,mode)
	local num = num+0.5*mode
	return num-num%mode
end

--Lua table内容比对是否相等(深度比较) --此方法局限在于，不支持Key为table类型，不支持table中包含相同key
function table_eq(t1,t2,ignore_mt)
	local ty1 = type(t1)
	local ty2 = type(t2)
	if ty1 ~= ty2 then return false end
	-- non-table types can be directly compared
	if ty1 ~= 'table' and ty2 ~= 'table' then return t1 == t2 end
	-- as well as tables which have the metamethod __eq
	local mt = getmetatable(t1)
	if not ignore_mt and mt and mt.__eq then return t1 == t2 end
	for k1,v1 in pairs(t1) do
		local v2 = t2[k1]
		if v2 == nil or not table_eq(v1,v2) then return false end
	end
	for k2,v2 in pairs(t2) do
		local v1 = t1[k2]
		if v1 == nil or not table_eq(v1,v2) then return false end
	end
	return true
end

function DicToLuaTable(Dic)
	--将C#的Dic转成Lua的Table
	local dic = {}
	if Dic then
		local iter = Dic:GetEnumerator()
		while iter:MoveNext() do
			local k = iter.Current.Key
			local v = iter.Current.Value
			dic[k] = v
		end
	end
	return dic
end


function ListToTable(List)
	--将C#的List转成Lua的Table
	local list = {}
	if List then
		local index = 1
		local iter = List:GetEnumerator()
		while iter:MoveNext() do
			local v = iter.Current
			list[index] = v
			index = index + 1
		end
	else
		logError("Error,CSharpList is null")
	end
	return list
end

function GetValue(tab, key, default)
	--获取tab中key对应的value
	if(tab[key] == nil) then
		return default
	end
	return tab[key]
end

function IsInTable(value, tbl)
	for k,v in ipairs(tbl) do
		if v == value then
			return true;
		end
	end
	return false;
end

--数组里插入另一个数组
function AppendArray(retTbl, addTbl)
	for k,v in ipairs(addTbl) do
		table.insert(retTbl,v)
	end
	return retTbl
end