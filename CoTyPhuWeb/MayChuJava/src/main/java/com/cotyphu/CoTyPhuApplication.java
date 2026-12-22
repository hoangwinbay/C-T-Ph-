package com.cotyphu;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.http.CacheControl;
import org.springframework.web.servlet.config.annotation.CorsRegistry;
import org.springframework.web.servlet.config.annotation.ResourceHandlerRegistry;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;

@SpringBootApplication
public class CoTyPhuApplication implements WebMvcConfigurer {

    @Value("${cotyphu.frontend.dir:../PhiaNguoiChoi}")
    private String frontendDir;

    public static void main(String[] args) {
        SpringApplication.run(CoTyPhuApplication.class, args);
    }

    private String resolveFrontendUri(String subFolder) {
        Path p1 = Paths.get(frontendDir, subFolder).toAbsolutePath().normalize();
        if (Files.exists(p1)) {
            return p1.toUri().toString();
        }
        Path p2 = Paths.get("CoTyPhuWeb/PhiaNguoiChoi", subFolder).toAbsolutePath().normalize();
        if (Files.exists(p2)) {
            return p2.toUri().toString();
        }
        Path p3 = Paths.get("PhiaNguoiChoi", subFolder).toAbsolutePath().normalize();
        return p3.toUri().toString();
    }

    @Override
    public void addResourceHandlers(ResourceHandlerRegistry registry) {
        registry.addResourceHandler("/giao_dien/**")
                .addResourceLocations(resolveFrontendUri("giao_dien"))
                .setCacheControl(CacheControl.noStore());
        registry.addResourceHandler("/giao_dien_trang_tri/**")
                .addResourceLocations(resolveFrontendUri("giao_dien_trang_tri"));
        registry.addResourceHandler("/xu_ly_giao_dien/**")
                .addResourceLocations(resolveFrontendUri("xu_ly_giao_dien"));
        registry.addResourceHandler("/hinh_anh/**")
                .addResourceLocations(resolveFrontendUri("hinh_anh"));
        registry.addResourceHandler("/**")
                .addResourceLocations("classpath:/static/");
    }

    @Override
    public void addCorsMappings(CorsRegistry registry) {
        registry.addMapping("/**")
                .allowedOrigins("*")
                .allowedMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                .allowedHeaders("*");
    }
}
