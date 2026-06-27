package br.com.codeteam.codeteamapiwebadmin.model;

import lombok.Builder;
import lombok.Data;

@Data
@Builder
public class UserResource {
    private String label;
    private String name;
    private String route;
    private String icon;

}
