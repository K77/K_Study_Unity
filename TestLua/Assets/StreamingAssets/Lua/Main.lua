package.cpath = package.cpath .. ';/Users/k/Library/Application Support/JetBrains/Rider2021.1/plugins/EmmyLua/classes/debugger/emmy/mac/?.dylib'
local dbg = require('emmy_core')
dbg.tcpConnect('localhost', 9966)


print('hello world main')

--require 'First'