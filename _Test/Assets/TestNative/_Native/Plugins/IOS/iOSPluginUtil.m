//
//  iOSPluginUtil.m
//  router
//
//  Created by liang on 2018/12/27.
//  Copyright © 2018 Wireless Department. All rights reserved.
//

#import "iOSPluginUtil.h"
#import <SystemConfiguration/CaptiveNetwork.h>

#import<CoreTelephony/CTCarrier.h>
#import <CoreTelephony/CTTelephonyNetworkInfo.h>

#import <UIKit/UIFeedbackGenerator.h>

@implementation iOSPluginUtil

/**
 * 获取连接wifi的信息
 * @return 表示wifi名
 */
char* getBSSID()
{
    NSLog(@"getBSSID");
    NSString *name=@"";
    NSArray *ifs = (__bridge_transfer id)CNCopySupportedInterfaces();
    if(ifs != nil && ifs.count >= 1){
        NSString *ifnam = ifs[0];
        NSString *bssid = ((__bridge_transfer id)CNCopyCurrentNetworkInfo((__bridge CFStringRef)ifnam))[@"BSSID"];
        if(bssid!=nil){
            name=bssid;
        }
    }
    return MakeStringCopy([name cStringUsingEncoding:NSUTF8StringEncoding]);
}

char* getCountryIso()
{
	CTTelephonyNetworkInfo *network_Info = [CTTelephonyNetworkInfo new];

	if(network_Info == nil || network_Info.subscriberCellularProvider == nil){
        return MakeStringCopy("");
    }

	return MakeStringCopy([network_Info.subscriberCellularProvider.mobileCountryCode cStringUsingEncoding:NSUTF8StringEncoding]);

	//NSLog(@"country code is: %@", carrier.mobileCountryCode);

	//will return the actual country code
	//NSLog(@"ISO country code is: %@", carrier.isoCountryCode);

    // NSLocale *currentLocale = [NSLocale currentLocale];  // get the current locale.
    // NSString *countryCode = [currentLocale objectForKey:NSLocaleCountryCode];
    
    // return MakeStringCopy([countryCode cStringUsingEncoding:NSUTF8StringEncoding]);
}

char* MakeStringCopy(const char* string)
{
    if (string == NULL)
        return NULL;
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

void setVibratorIOS()
{
    UIImpactFeedbackGenerator *feedBackGenertor = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
    [feedBackGenertor impactOccurred];
}

@end
