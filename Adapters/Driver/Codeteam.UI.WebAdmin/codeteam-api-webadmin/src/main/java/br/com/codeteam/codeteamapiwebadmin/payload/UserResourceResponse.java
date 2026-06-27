package br.com.codeteam.codeteamapiwebadmin.payload;


import br.com.codeteam.codeteamapiwebadmin.model.UserResource;
import lombok.Data;

import java.util.List;

@Data
public class UserResourceResponse {

    private List<UserResource> resources;

}
