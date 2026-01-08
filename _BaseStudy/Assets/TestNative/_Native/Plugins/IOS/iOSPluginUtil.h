//
//  iOSPluginUtil.h
//  router
//
//  Created by liang on 2018/12/27.
//  Copyright © 2018 Wireless Department. All rights reserved.
//

#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

@interface iOSPluginUtil : NSObject

#ifdef __cplusplus
extern "C" {
#endif
	char* getBSSID(void);
	char* getCountryIso(void);
	void setVibratorIOS(void);
#ifdef __cplusplus
}
#endif

@end

NS_ASSUME_NONNULL_END
