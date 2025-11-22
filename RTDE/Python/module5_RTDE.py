#!/usr/bin/env python
# Copyright (c) 2016, Universal Robots A/S,
# All rights reserved.
# Redistribution and use in source and binary forms, with or without
# modification, are permitted provided that the following conditions are met:
#    * Redistributions of source code must retain the above copyright
#      notice, this list of conditions and the following disclaimer.
#    * Redistributions in binary form must reproduce the above copyright
#      notice, this list of conditions and the following disclaimer in the
#      documentation and/or other materials provided with the distribution.
#    * Neither the name of the Universal Robots A/S nor the names of its
#      contributors may be used to endorse or promote products derived
#      from this software without specific prior written permission.
# THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
# ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
# WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
# DISCLAIMED. IN NO EVENT SHALL UNIVERSAL ROBOTS A/S BE LIABLE FOR ANY
# DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES
# (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
# LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND
# ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
# (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
# SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
import logging

import rtde.rtde as rtde
import rtde.rtde_config as rtde_config

import rtde.serialize as serial

import sys
sys.path.append('..')

# logging.basicConfig(level=logging.INFO)

ROBOT_HOST = '192.168.0.31'
ROBOT_PORT = 30004
config_filename = 'RegisterRTDE_configuration.xml'

logging.getLogger().setLevel(logging.INFO)

conf = rtde_config.ConfigFile(config_filename)


# Set bit
# A = set_bit(A,2)
def set_bit(data,address):
    data = (data | (0x01 << address))
    return data
# Clear Bit
# A = clear_bit(A,2)
def clear_bit(data,address):
    data = (data & ~(0x01 << address))
    return data
# Set bits
# A = set_bits(A,[1,3,5,7])
# A = set_bits(0,[1,3,5,7]) it is also fine, upto you
def set_bits(data,area):
    if len(area) != 0:
        for i in range(0,len(area)):
            data = (data | (0x01 << area[i]))
    return data
# Clear bits
# A = clear_bits(A,[3,5,7])
def clear_bits(data,area):
    if len(area) != 0:
        for i in range(0,len(area)):
            data = (data & ~(0x01 << area[i]))
    return data


def DefineXmlInput(Con,Name):
    in_names, in_types = conf.get_recipe(Name)
    #print("Add the Parameter name = " + str(in_names) + " Type = " + str(in_types))
    inputData = Con.send_input_setup(in_names, in_types)
    for i in range(0,len(in_names)):
        inputData.__dict__[in_names[i]] = 0
        #print("Parameter : " + in_names[i] + " Initialize Done")
    return inputData

def DefineXmlOutput(Con,Name):
    out_names, out_types = conf.get_recipe(Name)
    con.send_output_setup(out_names, out_types)
    return True

keep_running = True

con = rtde.RTDE(ROBOT_HOST, ROBOT_PORT)
con.connect()

ConnResult = con.is_connected()
print("Connect state = " + str(ConnResult))

# get controller version
con.get_controller_version()

# setup recipes
BoolToRobot = DefineXmlInput(con,'BoolToRobot')
IntToRobot = DefineXmlInput(con,'IntToRobot')
DoubleToRobot = DefineXmlInput(con,'DoubleToRobot')

DefineXmlOutput(con,'IntFromRobot')
DefineXmlOutput(con,'test')

# start data synchronization
if not con.send_start():
    sys.exit()
# control loop
while keep_running:
    # receive the current state
    inData = con.receive()

    if inData is None:
        break;


    #Way 1 to read serialized data
    print("Data = " + str(inData.__dict__["output_int_register_1"]))

    # send data

    BoolToRobot.input_bit_registers0_to_31 = 1
    con.send(BoolToRobot)

    DoubleToRobot.input_double_register_0 = 0.02
    DoubleToRobot.input_double_register_1 = -0.03
    DoubleToRobot.input_double_register_5 = 3.14
    con.send(DoubleToRobot)

    keep_running = 0

con.send_pause()

con.disconnect()
