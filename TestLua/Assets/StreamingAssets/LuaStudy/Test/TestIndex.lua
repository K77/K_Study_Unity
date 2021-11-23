mind = {foo =3}

function aaa()
    return 11
end
a = setmetatable({},{__index = aaa})

print(a.foo)