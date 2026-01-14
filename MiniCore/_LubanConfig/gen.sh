#!/bin/bash

WORKSPACE=.
LUBAN_DLL=$WORKSPACE/Luban/Luban.dll
CONF_ROOT=.

dotnet $LUBAN_DLL \
    -t all \
    -d bin \
    -c cs-bin \
    --conf $CONF_ROOT/luban.conf \
    -x outputDataDir=output \
    -x outputCodeDir=output
